using System;

namespace OficinaMotos.Application.DTOs.Responses.Veiculo
{
    public class VeiculoHistoricoMecanicoResponseDTO
    {
        public long VeiculoId { get; set; }
        public long OrdemServicoId { get; set; }
        public long NumeroOs { get; set; }
        public DateTime DataAbertura { get; set; }
        public string StatusOs { get; set; } = string.Empty;
        public string ItemDescricao { get; set; } = string.Empty;
        public long PrestadorId { get; set; }
        public string PrestadorCodigo { get; set; } = string.Empty;
        public string MecanicoNome { get; set; } = string.Empty;
        public string? MecanicoMatricula { get; set; }
        public string? MecanicoNivel { get; set; }
    }
}
