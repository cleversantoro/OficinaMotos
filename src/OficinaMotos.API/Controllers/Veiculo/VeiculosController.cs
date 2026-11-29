using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaMotos.Application.DTOs.Requests.Veiculo;
using OficinaMotos.Application.DTOs.Responses.Veiculo;
using OficinaMotos.Application.Interfaces.OrdemServico;
using OficinaMotos.Application.Interfaces.Veiculo;

namespace OficinaMotos.API.Controllers.Veiculo
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class VeiculosController : ControllerBase
    {
        private readonly IVeiculoService _service;

        public VeiculosController(IVeiculoService service)
        {
            _service = service;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<VeiculoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(VeiculoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound(new { message = "Veículo não encontrado." });
            return Ok(item);
        }

        [HttpGet("{id:long}/historico-mecanicos")]
        [ProducesResponseType(typeof(List<VeiculoHistoricoMecanicoResponseDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetHistoricoMecanicos(
            long id,
            [FromServices] IOrdemServicoService ordemServicoService)
        {
            var veiculo = await _service.GetByIdAsync(id);
            if (veiculo == null) return NotFound(new { message = "Veículo não encontrado." });

            var ordens = await ordemServicoService.GetAllAsync();
            var historico = ordens
                .Where(os => os.VeiculoId == id && os.Itens != null)
                .SelectMany(os => os.Itens
                    .Where(item => item.PrestadorId.HasValue)
                    .Select(item => new VeiculoHistoricoMecanicoResponseDTO
                    {
                        VeiculoId = id,
                        OrdemServicoId = os.Id,
                        NumeroOs = os.Numero,
                        DataAbertura = os.DataAbertura,
                        StatusOs = os.Status.ToString(),
                        ItemDescricao = item.Descricao,
                        PrestadorId = item.PrestadorId!.Value,
                        PrestadorCodigo = item.Prestador?.Codigo ?? string.Empty,
                        MecanicoNome = item.Prestador?.Pessoa?.NomeExibicao
                                       ?? item.Prestador?.Pessoa?.Nome
                                       ?? item.Prestador?.Codigo
                                       ?? $"Prestador #{item.PrestadorId}",
                        MecanicoMatricula = item.Prestador?.Mecanico?.Matricula,
                        MecanicoNivel = item.Prestador?.Mecanico?.Nivel
                    }))
                .OrderByDescending(h => h.DataAbertura)
                .ToList();

            return Ok(historico);
        }

        [HttpPost]
        [ProducesResponseType(typeof(VeiculoResponseDTO), StatusCodes.Status201Created)]
        public async Task<IActionResult> Create([FromBody] CreateVeiculoDTO request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Gerente,Recepcionista")]
        [ProducesResponseType(typeof(VeiculoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateVeiculoDTO request)
        {
            var updated = await _service.UpdateAsync(id, request);
            if (updated == null) return NotFound(new { message = "Veículo não encontrado." });
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Gerente")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { message = "Veículo não encontrado." });
            return NoContent();
        }
    }
}
