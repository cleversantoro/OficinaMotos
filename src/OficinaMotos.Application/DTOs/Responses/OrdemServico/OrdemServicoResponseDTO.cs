using OficinaMotos.Application.DTOs.Responses.Cliente;
using OficinaMotos.Application.DTOs.Responses.Pessoas;
using OficinaMotos.Application.DTOs.Responses.Veiculo;
using OficinaMotos.Domain.Entities;
using OficinaMotos.Domain.Enums;
using System;

namespace OficinaMotos.Application.DTOs.Responses.OrdemServico
{
    public class OrdemServicoResponseDTO
    {
        public long Id { get; set; }
        public long Numero { get; set; }
        public long ClienteId { get; set; }
        public ClienteResponseDTO? Cliente { get; set; }
        public long? VeiculoId { get; set; }
        public VeiculoResponseDTO? Veiculo { get; set; }
        public string DescricaoProblema { get; set; } = string.Empty;
        public string? Diagnostico { get; set; }
        public OrdemServicoEnum Status { get; set; }
        public OrdemServicoPrioridade Prioridade { get; set; }
        public DateTime DataAbertura { get; set; }
        public DateTime? PrevisaoEntrega { get; set; }
        public DateTime? DataConclusao { get; set; }
        public decimal ValorPecas { get; set; }
        public decimal ValorServicos { get; set; }
        public decimal Desconto { get; set; }
        public decimal ValorTotal { get; set; }
        public string? Observacoes { get; set; }
        public List<OrdemServicoAnexoResponseDTO> Anexos { get; set; } = new();     
        public List<OrdemServicoAvaliacaoResponseDTO> Avaliacoes { get; set; } = new();
        public List<OrdemServicoChecklistResponseDTO> CheckLists { get; set; } = new();
        public List<OrdemServicoItemResponseDTO> Itens { get; set; } = new();
        public List<OrdemServicoObservacaoResponseDTO> ListaObservacoes { get; set; } = new();
        public List<OrdemServicoHistoricoResponseDTO> Historico { get; set; } = new();
        public List<OrdemServicoPagamentoResponseDTO> Pagamentos { get; set; } = new();
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
