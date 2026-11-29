using FluentAssertions;
using OficinaMotos.Application.DTOs.Requests.Cliente;
using OficinaMotos.Application.DTOs.Responses.Cliente;
using OficinaMotos.Domain.Entities;
using System.Collections.Generic;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using Xunit;

namespace OficinaMotos.Tests.Integration
{
    public class ClienteControllerIntegrationTests
    {
        private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        [Fact]
        public async Task GetAll_WithoutToken_ReturnsUnauthorized()
        {
            // Arrange (T-029.3)
            await using var factory = new OficinaMotosWebApplicationFactory();
            using var client = factory.CreateClient();

            // Act
            var response = await client.GetAsync("/api/v1/Clientes");

            // Assert
            response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        }

        [Fact]
        public async Task Crud_WithAuthenticatedClient_Succeeds()
        {
            // Arrange (T-029.3)
            await using var factory = new OficinaMotosWebApplicationFactory();
            using var client = await factory.CreateAuthenticatedClientAsync();

            var createDto = new CreateClienteDTO
            {
                PessoaId = 1,
                Codigo = 5001,
                OrigemId = 1,
                Status = ClienteStatus.Ativo,
                Vip = false,
                Observacoes = "Cliente integração inicial"
            };

            // 1. POST /api/v1/Clientes (Create)
            var createResponse = await client.PostAsJsonAsync("/api/v1/Clientes", createDto);
            createResponse.StatusCode.Should().Be(HttpStatusCode.Created);

            var created = await createResponse.Content.ReadFromJsonAsync<ClienteResponseDTO>(JsonOptions);
            created.Should().NotBeNull();
            created!.Id.Should().BeGreaterThan(0);
            created.PessoaId.Should().Be(1);
            created.Codigo.Should().Be(5001);

            var clienteId = created.Id;

            // 2. GET /api/v1/Clientes/{id} (Read by ID)
            var getByIdResponse = await client.GetAsync($"/api/v1/Clientes/{clienteId}");
            getByIdResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var fetched = await getByIdResponse.Content.ReadFromJsonAsync<ClienteResponseDTO>(JsonOptions);
            fetched.Should().NotBeNull();
            fetched!.Id.Should().Be(clienteId);
            fetched.PessoaId.Should().Be(1);
            fetched.Pessoa.Should().NotBeNull();
            fetched.Pessoa!.Documento.Should().Be("52998224725");

            // 3. GET /api/v1/Clientes (Read All)
            var getAllResponse = await client.GetAsync("/api/v1/Clientes");
            getAllResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var allClientes = await getAllResponse.Content.ReadFromJsonAsync<List<ClienteResponseDTO>>(JsonOptions);
            allClientes.Should().NotBeNull();
            allClientes!.Should().Contain(c => c.Id == clienteId && c.PessoaId == 1);

            // 4. PUT /api/v1/Clientes/{id} (Update)
            var updateDto = new UpdateClienteDTO
            {
                PessoaId = 1,
                Codigo = 5001,
                Status = ClienteStatus.Ativo,
                Vip = true,
                Observacoes = "Cliente recorrente",
                OrigemId = 1
            };

            var updateResponse = await client.PutAsJsonAsync($"/api/v1/Clientes/{clienteId}", updateDto);
            updateResponse.StatusCode.Should().Be(HttpStatusCode.OK);
            var updated = await updateResponse.Content.ReadFromJsonAsync<ClienteResponseDTO>(JsonOptions);
            updated.Should().NotBeNull();
            updated!.Vip.Should().BeTrue();
            updated.Observacoes.Should().Be("Cliente recorrente");

            // 5. DELETE /api/v1/Clientes/{id} (Soft Delete)
            var deleteResponse = await client.DeleteAsync($"/api/v1/Clientes/{clienteId}");
            deleteResponse.StatusCode.Should().Be(HttpStatusCode.NoContent);

            // 6. GET /api/v1/Clientes/{id} after delete -> 404 NotFound
            var getDeletedResponse = await client.GetAsync($"/api/v1/Clientes/{clienteId}");
            getDeletedResponse.StatusCode.Should().Be(HttpStatusCode.NotFound);
        }
    }
}
