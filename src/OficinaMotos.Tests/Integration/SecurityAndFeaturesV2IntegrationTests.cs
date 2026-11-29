using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using OficinaMotos.API.Security;
using OficinaMotos.Application.DTOs.Requests.Auth;
using OficinaMotos.Application.DTOs.Responses.Auth;
using OficinaMotos.Application.DTOs.Responses.OrdemServico;
using OficinaMotos.Domain.Entities;
using OficinaMotos.Infrastructure.Context;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Threading.Tasks;
using Xunit;

namespace OficinaMotos.Tests.Integration
{
    public class SecurityAndFeaturesV2IntegrationTests : IClassFixture<OficinaMotosWebApplicationFactory>
    {
        private readonly OficinaMotosWebApplicationFactory _factory;

        public SecurityAndFeaturesV2IntegrationTests(OficinaMotosWebApplicationFactory factory)
        {
            _factory = factory;
        }

        [Fact]
        public async Task Login_DeveEmitirCookieHttpOnly_EPermitirRequisicaoAutenticadaApenasComCookie()
        {
            // Arrange (US-043 / T-043.2)
            using var client = _factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions
            {
                HandleCookies = false
            });

            // Act 1: Login
            var loginResponse = await client.PostAsJsonAsync("/api/v1/Auth/login", new LoginRequestDTO
            {
                Email = OficinaMotosWebApplicationFactory.AdminEmail,
                Password = OficinaMotosWebApplicationFactory.AdminPassword
            });

            // Assert 1: Set-Cookie HttpOnly presente
            loginResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            loginResponse.Headers.TryGetValues("Set-Cookie", out var setCookies).Should().BeTrue();
            var authCookieHeader = setCookies!.FirstOrDefault(c => c.StartsWith($"{RbacRoles.AccessTokenCookieName}=", StringComparison.Ordinal));
            authCookieHeader.Should().NotBeNull();
            authCookieHeader!.ToLowerInvariant().Should().Contain("httponly");

            // Act 2: GET autenticado enviando SOMENTE o cookie (sem Authorization: Bearer)
            var cookiePair = authCookieHeader.Split(';')[0];
            var request = new HttpRequestMessage(HttpMethod.Get, "/api/v1/Clientes");
            request.Headers.Add("Cookie", cookiePair);
            var apiResponse = await client.SendAsync(request);

            // Assert 2: 200 OK autenticado via cookie
            apiResponse.StatusCode.Should().Be(HttpStatusCode.OK);
        }

        [Fact]
        public async Task RbacConvention_UsuarioConsulta_PodeLerMasRecebe403EmEscrita()
        {
            // Arrange (US-043 / T-043.1)
            using var baseClient = _factory.CreateClient();
            const string consultaEmail = "consulta.rbac@oficinamotos.com";
            const string consultaPassword = "SenhaConsulta@123";

            using (var scope = _factory.Services.CreateScope())
            {
                var db = scope.ServiceProvider.GetRequiredService<OficinaContext>();
                if (!db.SegUsuarios.Any(u => u.Email == consultaEmail))
                {
                    var perfilConsulta = new SegPerfil { Nome = "Consulta", Descricao = "Somente leitura" };
                    db.SegPerfis.Add(perfilConsulta);
                    await db.SaveChangesAsync();

                    var usuarioConsulta = new SegUsuario
                    {
                        Nome = "Usuário Consulta",
                        Email = consultaEmail,
                        Login = "consulta.rbac",
                        Senha = BCrypt.Net.BCrypt.HashPassword(consultaPassword),
                        Status = 1
                    };
                    db.SegUsuarios.Add(usuarioConsulta);
                    await db.SaveChangesAsync();

                    db.SegUsuariosPerfis.Add(new SegUsuarioPerfil
                    {
                        UsuarioId = usuarioConsulta.Id,
                        PerfilId = perfilConsulta.Id,
                        Ativo = true
                    });
                    await db.SaveChangesAsync();
                }
            }

            var loginResp = await baseClient.PostAsJsonAsync("/api/v1/Auth/login", new LoginRequestDTO
            {
                Email = consultaEmail,
                Password = consultaPassword
            });
            loginResp.EnsureSuccessStatusCode();
            var loginData = await loginResp.Content.ReadFromJsonAsync<LoginResponseDTO>();

            baseClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginData!.Token);

            // Act & Assert 1: GET permitido para Consulta
            var getResp = await baseClient.GetAsync("/api/v1/Fornecedores");
            getResp.StatusCode.Should().Be(HttpStatusCode.OK);

            // Act & Assert 2: POST bloqueado com 403 Forbidden pela RbacAuthorizationConvention
            var postResp = await baseClient.PostAsJsonAsync("/api/v1/Fornecedores", new { pessoaId = 1, codigo = "FOR-RBAC", tipo = "PECAS" });
            postResp.StatusCode.Should().Be(HttpStatusCode.Forbidden);
        }

        [Fact]
        public async Task OrdemServicos_ExportarCsvEAgenda_DevemRetornar200ComConteudoEsperado()
        {
            // Arrange (US-043 / T-043.3)
            using var client = await _factory.CreateAuthenticatedClientAsync();

            // Act 1: Exportar CSV
            var csvResp = await client.GetAsync("/api/v1/OrdemServicos/exportar-csv");
            csvResp.StatusCode.Should().Be(HttpStatusCode.OK);
            csvResp.Content.Headers.ContentType!.MediaType.Should().Be("text/csv");
            var csvText = await csvResp.Content.ReadAsStringAsync();
            csvText.Should().Contain("Id;Numero;ClienteId;VeiculoId;Status;Prioridade;DataAbertura");

            // Act 2: Agenda de OS
            var agendaResp = await client.GetAsync("/api/v1/OrdemServicos/agenda");
            agendaResp.StatusCode.Should().Be(HttpStatusCode.OK);
            var agenda = await agendaResp.Content.ReadFromJsonAsync<List<OrdemServicoResponseDTO>>();
            agenda.Should().NotBeNull();
        }
    }
}
