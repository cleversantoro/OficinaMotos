using OficinaMotos.Application.DTOs.Responses.Cliente;
using System;

namespace OficinaMotos.Application.DTOs.Responses.Veiculo
{
    public class VeiculoResponseDTO
    {
        public long Id { get; set; }
        public long ClienteId { get; set; }
        
        public long? MarcaId { get; set; }
        public VeiculoMarcaResponseDTO? Marca { get; set; }

        public long? ModeloId { get; set; }
        public VeiculoModeloResponseDTO? Modelo { get; set; }

        public string? Codigo { get; set; }
        public string? Placa { get; set; }
        public string? Renavam { get; set; }
        public string? Chassi { get; set; }
        public short? AnoFabricacao { get; set; }
        public short? AnoModelo { get; set; }
        public string? Cor { get; set; }
        public string? Combustivel { get; set; }
        public int? Quilometragem { get; set; }
        public string? Observacoes { get; set; }
        public bool Ativo { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }
}
