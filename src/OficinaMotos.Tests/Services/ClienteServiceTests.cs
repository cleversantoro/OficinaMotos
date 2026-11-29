using FluentAssertions;
using Microsoft.EntityFrameworkCore;
using OficinaMotos.Application.DTOs.Requests.Cliente;
using OficinaMotos.Application.Services.Cliente;
using OficinaMotos.Domain.Entities;
using OficinaMotos.Domain.Exceptions;
using OficinaMotos.Infrastructure.Context;
using OficinaMotos.Infrastructure.Repositories.ClienteRepo;
using OficinaMotos.Tests.Helpers;
using System;
using System.Threading.Tasks;
using Xunit;

namespace OficinaMotos.Tests.Services
{
    public class ClienteServiceTests
    {
        private static async Task<Pessoa> CreatePessoaAsync(OficinaContext context, long id, string documento, string nome = "Pessoa Cliente")
        {
            var existing = await context.Pessoas.FirstOrDefaultAsync(p => p.Id == id);
            if (existing != null) return existing;

            var pessoa = new Pessoa
            {
                Codigo = id,
                TipoPessoa = "PF",
                Documento = documento,
                Nome = nome,
                NomeExibicao = nome
            };
            pessoa.GetType().GetProperty("Id")?.SetValue(pessoa, id);
            context.Pessoas.Add(pessoa);
            await context.SaveChangesAsync();
            return pessoa;
        }

        [Fact]
        public async Task Create_PF_WithValidPessoaId_Succeeds()
        {
            // Arrange (T-027.1)
            await using var context = TestDbContextFactory.Create();
            await CreatePessoaAsync(context, 1, "52998224725", "Carlos Eduardo Oliveira");
            var repository = new ClienteRepository(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var sut = new ClienteService(repository, mapper);

            var request = new CreateClienteDTO
            {
                PessoaId = 1,
                Codigo = 1001,
                Status = ClienteStatus.Ativo,
                Vip = false,
                Observacoes = "Cliente PF novo"
            };

            // Act
            var result = await sut.CreateAsync(request);

            // Assert
            result.Should().NotBeNull();
            result.Id.Should().BeGreaterThan(0);
            result.PessoaId.Should().Be(1);
            result.Codigo.Should().Be(1001);
            result.Status.Should().Be(ClienteStatus.Ativo);
            result.Observacoes.Should().Be("Cliente PF novo");

            var persisted = await context.Clientes.SingleOrDefaultAsync(c => c.Id == result.Id);
            persisted.Should().NotBeNull();
            persisted!.DeletedAt.Should().BeNull();
        }

        [Fact]
        public async Task Create_WithoutPessoaId_ThrowsDomainException()
        {
            // Arrange (T-027.2)
            await using var context = TestDbContextFactory.Create();
            var repository = new ClienteRepository(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var sut = new ClienteService(repository, mapper);

            var invalidRequest = new CreateClienteDTO
            {
                PessoaId = 0,
                Codigo = 1002,
                Status = ClienteStatus.Ativo
            };

            // Act
            Func<Task> act = async () => await sut.CreateAsync(invalidRequest);

            // Assert
            await act.Should()
                .ThrowAsync<DomainException>()
                .WithMessage("*PessoaId*");

            var count = await context.Clientes.CountAsync();
            count.Should().Be(0);
        }

        [Fact]
        public async Task Delete_SetsDeletedAt_NotPhysicalDelete()
        {
            // Arrange (T-027.3)
            await using var context = TestDbContextFactory.Create();
            await CreatePessoaAsync(context, 1, "98765432100", "Cliente Para Exclusao Logica");
            var repository = new ClienteRepository(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var sut = new ClienteService(repository, mapper);

            var created = await sut.CreateAsync(new CreateClienteDTO
            {
                PessoaId = 1,
                Codigo = 1003,
                Status = ClienteStatus.Ativo
            });

            // Act
            var deleted = await sut.DeleteAsync(created.Id);

            // Assert
            deleted.Should().BeTrue();

            var physicalRecord = await context.Clientes
                .IgnoreQueryFilters()
                .SingleOrDefaultAsync(c => c.Id == created.Id);

            physicalRecord.Should().NotBeNull("a exclusão deve ser lógica (soft delete) e não remover fisicamente o registro");
            physicalRecord!.DeletedAt.Should().NotBeNull();
        }

        [Fact]
        public async Task GetById_DeletedClient_ReturnsNull()
        {
            // Arrange (T-027.4)
            await using var context = TestDbContextFactory.Create();
            await CreatePessoaAsync(context, 1, "12312312387", "Cliente Oculto Apos Delete");
            var repository = new ClienteRepository(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var sut = new ClienteService(repository, mapper);

            var created = await sut.CreateAsync(new CreateClienteDTO
            {
                PessoaId = 1,
                Codigo = 1004,
                Status = ClienteStatus.Ativo
            });

            await sut.DeleteAsync(created.Id);
            context.ChangeTracker.Clear();

            // Act
            var result = await sut.GetByIdAsync(created.Id);

            // Assert
            result.Should().BeNull();
        }
    }
}
