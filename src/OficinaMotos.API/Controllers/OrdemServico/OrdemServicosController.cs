using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OficinaMotos.Application.DTOs.Requests.OrdemServico;
using OficinaMotos.Application.DTOs.Responses.OrdemServico;
using OficinaMotos.Application.Interfaces.OrdemServico;
using OficinaMotos.Domain.Enums;
using System.Globalization;
using System.Text;

namespace OficinaMotos.API.Controllers.OrdemServico
{
    [ApiController]
    [Route("api/v1/[controller]")]
    [Authorize]
    public class OrdemServicosController : ControllerBase
    {
        private readonly IOrdemServicoService _service;
        private readonly IPdfService _pdfService;

        public OrdemServicosController(IOrdemServicoService service, IPdfService pdfService)
        {
            _service = service;
            _pdfService = pdfService;
        }

        [HttpGet]
        [ProducesResponseType(typeof(List<OrdemServicoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("exportar-csv")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        public async Task<IActionResult> ExportarCsv(
            [FromQuery] string? status = null,
            [FromQuery] DateTime? inicio = null,
            [FromQuery] DateTime? fim = null)
        {
            var ordens = await _service.GetAllAsync();
            var filtradas = ordens.AsEnumerable();

            if (!string.IsNullOrWhiteSpace(status))
            {
                filtradas = filtradas.Where(o => string.Equals(o.Status.ToString(), status.Trim(), StringComparison.OrdinalIgnoreCase));
            }
            if (inicio.HasValue)
            {
                filtradas = filtradas.Where(o => o.DataAbertura.Date >= inicio.Value.Date);
            }
            if (fim.HasValue)
            {
                filtradas = filtradas.Where(o => o.DataAbertura.Date <= fim.Value.Date);
            }

            var sb = new StringBuilder();
            sb.AppendLine("Id;Numero;ClienteId;VeiculoId;Status;Prioridade;DataAbertura;PrevisaoEntrega;DataConclusao;ValorTotal;DescricaoProblema");
            foreach (var os in filtradas.OrderByDescending(o => o.DataAbertura))
            {
                var desc = (os.DescricaoProblema ?? string.Empty).Replace("\"", "\"\"").Replace("\r", " ").Replace("\n", " ");
                sb.AppendLine(string.Join(";",
                    os.Id,
                    os.Numero,
                    os.ClienteId,
                    os.VeiculoId?.ToString() ?? string.Empty,
                    os.Status,
                    os.Prioridade,
                    os.DataAbertura.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture),
                    os.PrevisaoEntrega?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? string.Empty,
                    os.DataConclusao?.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) ?? string.Empty,
                    os.ValorTotal.ToString("F2", CultureInfo.InvariantCulture),
                    $"\"{desc}\""));
            }

            var bom = Encoding.UTF8.GetPreamble();
            var content = Encoding.UTF8.GetBytes(sb.ToString());
            var bytes = new byte[bom.Length + content.Length];
            Buffer.BlockCopy(bom, 0, bytes, 0, bom.Length);
            Buffer.BlockCopy(content, 0, bytes, bom.Length, content.Length);

            return File(bytes, "text/csv; charset=utf-8", $"ordens-servico-{DateTime.UtcNow:yyyyMMdd}.csv");
        }

        [HttpGet("agenda")]
        [ProducesResponseType(typeof(List<OrdemServicoResponseDTO>), StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAgenda([FromQuery] DateTime? inicio = null, [FromQuery] DateTime? fim = null)
        {
            var dataInicio = (inicio ?? DateTime.UtcNow.Date).Date;
            var dataFim = (fim ?? dataInicio.AddDays(30)).Date.AddDays(1).AddTicks(-1);

            var ordens = await _service.GetAllAsync();
            var agendadas = ordens
                .Where(o => o.Status != OrdemServicoEnum.Cancelada)
                .Where(o =>
                {
                    var refDate = o.PrevisaoEntrega ?? o.DataAbertura;
                    return refDate >= dataInicio && refDate <= dataFim;
                })
                .OrderBy(o => o.PrevisaoEntrega ?? o.DataAbertura)
                .ToList();

            return Ok(agendadas);
        }

        [HttpGet("{id}")]
        [ProducesResponseType(typeof(OrdemServicoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetById(long id)
        {
            var item = await _service.GetByIdAsync(id);
            if (item == null) return NotFound(new { message = "Ordem de serviço não encontrada." });
            return Ok(item);
        }

        [HttpGet("{id:long}/pdf")]
        [ProducesResponseType(typeof(FileContentResult), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetPdf(long id)
        {
            var pdfBytes = await _pdfService.GerarOrdemServicoPdfAsync(id);
            if (pdfBytes == null || pdfBytes.Length == 0)
            {
                return NotFound(new { message = "Ordem de serviço não encontrada." });
            }

            return File(pdfBytes, "application/pdf", $"os-{id}.pdf");
        }

        [HttpPost]
        [ProducesResponseType(typeof(OrdemServicoResponseDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        public async Task<IActionResult> Create([FromBody] CreateOrdemServicoDTO request)
        {
            var created = await _service.CreateAsync(request);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Administrador,Gerente,Recepcionista,Mecânico")]
        [ProducesResponseType(typeof(OrdemServicoResponseDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Update(long id, [FromBody] UpdateOrdemServicoDTO request)
        {
            var updated = await _service.UpdateAsync(id, request);
            if (updated == null) return NotFound(new { message = "Ordem de serviço não encontrada." });
            return Ok(updated);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Administrador,Gerente")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> Delete(long id)
        {
            var deleted = await _service.DeleteAsync(id);
            if (!deleted) return NotFound(new { message = "Ordem de serviço não encontrada." });
            return NoContent();
        }
    }
}
