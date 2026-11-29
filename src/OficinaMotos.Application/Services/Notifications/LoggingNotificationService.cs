using Microsoft.Extensions.Logging;
using OficinaMotos.Application.Interfaces.Notifications;
using System.Threading;
using System.Threading.Tasks;

namespace OficinaMotos.Application.Services.Notifications
{
    /// <summary>
    /// Implementação padrão desacoplada de notificações via logging estruturado.
    /// Pronta para substituição por provedor SMTP, SendGrid ou WhatsApp via DI.
    /// </summary>
    public class LoggingNotificationService : INotificationService
    {
        private readonly ILogger<LoggingNotificationService> _logger;

        public LoggingNotificationService(ILogger<LoggingNotificationService> logger)
        {
            _logger = logger;
        }

        public Task SendEmailAsync(string destinatario, string assunto, string corpo, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Notificação e-mail enfileirada | Destinatario={Destinatario} | Assunto={Assunto} | TamanhoCorpo={TamanhoCorpo}",
                destinatario, assunto, corpo?.Length ?? 0);
            return Task.CompletedTask;
        }

        public Task SendOrdemServicoStatusAsync(long ordemServicoId, string novoStatus, string? destinatario = null, CancellationToken cancellationToken = default)
        {
            _logger.LogInformation(
                "Notificação de status OS | OrdemServicoId={OrdemServicoId} | NovoStatus={NovoStatus} | Destinatario={Destinatario}",
                ordemServicoId, novoStatus, destinatario ?? "nao-informado");
            return Task.CompletedTask;
        }
    }
}
