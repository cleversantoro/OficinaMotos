using OficinaMotos.Application.DTOs.Requests.OrdemServico;
using OficinaMotos.Application.Services.OrdemServico;
using OficinaMotos.Domain.Entities;
using OficinaMotos.Domain.Enums;
using OficinaMotos.Infrastructure.Context;
using OficinaMotos.Infrastructure.Repositories.FinanceiroRepo;
using OficinaMotos.Infrastructure.Repositories.OrdemServicoRepo;
using OficinaMotos.Tests.Helpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Xunit;

namespace OficinaMotos.Tests.Services
{
    public class OrdemServicoPagamentoServiceTests
    {
        private static async Task<Cliente> CreateSeedClienteAsync(OficinaContext context)
        {
            var pessoa = new Pessoa
            {
                Codigo = 1,
                TipoPessoa = "PF",
                Nome = "Cliente Teste",
                NomeExibicao = "Cliente Teste",
                Documento = "12345678901"
            };
            await context.Pessoas.AddAsync(pessoa);
            await context.SaveChangesAsync();

            var cliente = new Cliente
            {
                Codigo = 1,
                PessoaId = pessoa.Id,
                Status = ClienteStatus.Ativo
            };
            await context.Clientes.AddAsync(cliente);
            await context.SaveChangesAsync();
            return cliente;
        }

        [Fact]
        public async Task RegistrarPagamentoAsync_PagamentoIntegral_DeveAtualizarStatusParaConcluidaEDataConclusao()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var cliente = await CreateSeedClienteAsync(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var osRepo = new OrdemServicoRepository(context);
            var pagRepo = new OrdemServicoPagamentoRepository(context);
            var crRepo = new FinanceiroContaReceberRepository(context);
            var service = new OrdemServicoService(osRepo, mapper, pagRepo, crRepo);

            var os = new OrdemServico
            {
                ClienteId = cliente.Id,
                VeiculoId = 1,
                DescricaoProblema = "Revisão geral",
                Status = OrdemServicoEnum.EmAndamento,
                Itens = new List<OrdemServicoItem>
                {
                    new OrdemServicoItem { Descricao = "Óleo", Quantidade = 2, ValorUnitario = 50, Total = 100 },
                    new OrdemServicoItem { Descricao = "Mão de Obra", Quantidade = 1, ValorUnitario = 150, Total = 150 }
                }
            };
            await osRepo.AddAsync(os);
            context.ChangeTracker.Clear();

            var request = new CreateOrdemServicoPagamentoDTO
            {
                OrdemServicoId = os.Id,
                Valor = 250m,
                Metodo = "PIX",
                Status = OrdemServicoPagamentoStatus.Pago,
                DataPagamento = DateTime.UtcNow,
                Observacao = "Pagamento integral PIX"
            };

            // Act
            var result = await service.RegistrarPagamentoAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(250m, result.Valor);
            Assert.Equal("PIX", result.Metodo);
            Assert.Equal(OrdemServicoEnum.Concluida.ToString(), result.StatusOrdemServico);

            var updatedOs = await osRepo.GetByIdAsync(os.Id);
            Assert.NotNull(updatedOs);
            Assert.Equal(OrdemServicoEnum.Concluida, updatedOs.Status);
            Assert.NotNull(updatedOs.DataConclusao);

            var contasReceber = await crRepo.GetAllAsync();
            Assert.Single(contasReceber);
            var cr = contasReceber.First();
            Assert.Equal(250m, cr.ValorOriginal);
            Assert.Equal(250m, cr.ValorRecebido);
            Assert.Equal(cliente.Id, cr.ClienteId);
            Assert.Equal("RECEBIDO", cr.Status);
            Assert.Contains($"OS #{os.Id}", cr.Descricao);
        }

        [Fact]
        public async Task RegistrarPagamentoAsync_PagamentoParcial_DeveManterStatusOperacional()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var cliente = await CreateSeedClienteAsync(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var osRepo = new OrdemServicoRepository(context);
            var pagRepo = new OrdemServicoPagamentoRepository(context);
            var crRepo = new FinanceiroContaReceberRepository(context);
            var service = new OrdemServicoService(osRepo, mapper, pagRepo, crRepo);

            var os = new OrdemServico
            {
                ClienteId = cliente.Id,
                VeiculoId = 1,
                DescricaoProblema = "Troca de relação",
                Status = OrdemServicoEnum.EmAndamento,
                Itens = new List<OrdemServicoItem>
                {
                    new OrdemServicoItem { Descricao = "Kit Relação", Quantidade = 1, ValorUnitario = 400, Total = 400 }
                }
            };
            await osRepo.AddAsync(os);
            context.ChangeTracker.Clear();

            var request = new CreateOrdemServicoPagamentoDTO
            {
                OrdemServicoId = os.Id,
                Valor = 150m,
                Metodo = "Dinheiro",
                Status = OrdemServicoPagamentoStatus.Pago,
                DataPagamento = DateTime.UtcNow
            };

            // Act
            var result = await service.RegistrarPagamentoAsync(request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(150m, result.Valor);
            Assert.Equal(OrdemServicoEnum.EmAndamento.ToString(), result.StatusOrdemServico);

            var updatedOs = await osRepo.GetByIdAsync(os.Id);
            Assert.NotNull(updatedOs);
            Assert.Equal(OrdemServicoEnum.EmAndamento, updatedOs.Status);
            Assert.Null(updatedOs.DataConclusao);
        }

        [Fact]
        public async Task RegistrarPagamentoAsync_OSCancelada_DeveLancarInvalidOperationException()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var cliente = await CreateSeedClienteAsync(context);
            var mapper = TestDbContextFactory.CreateMapper();
            var osRepo = new OrdemServicoRepository(context);
            var pagRepo = new OrdemServicoPagamentoRepository(context);
            var crRepo = new FinanceiroContaReceberRepository(context);
            var service = new OrdemServicoService(osRepo, mapper, pagRepo, crRepo);

            var os = new OrdemServico
            {
                ClienteId = cliente.Id,
                DescricaoProblema = "Cancelada pelo cliente",
                Status = OrdemServicoEnum.Cancelada
            };
            await osRepo.AddAsync(os);
            context.ChangeTracker.Clear();

            var request = new CreateOrdemServicoPagamentoDTO
            {
                OrdemServicoId = os.Id,
                Valor = 100m,
                Metodo = "PIX"
            };

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => service.RegistrarPagamentoAsync(request));
        }

        [Fact]
        public async Task RegistrarPagamentoAsync_OSInexistente_DeveLancarKeyNotFoundException()
        {
            // Arrange
            await using var context = TestDbContextFactory.Create();
            var mapper = TestDbContextFactory.CreateMapper();
            var osRepo = new OrdemServicoRepository(context);
            var pagRepo = new OrdemServicoPagamentoRepository(context);
            var crRepo = new FinanceiroContaReceberRepository(context);
            var service = new OrdemServicoService(osRepo, mapper, pagRepo, crRepo);

            var request = new CreateOrdemServicoPagamentoDTO
            {
                OrdemServicoId = 99999,
                Valor = 100m
            };

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => service.RegistrarPagamentoAsync(request));
        }
    }
}
