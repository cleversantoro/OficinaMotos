using System.Threading;
using System.Threading.Tasks;

namespace OficinaMotos.Application.Interfaces.Notifications
{
    public interface INotificationService
    {
        Task SendEmailAsync(string destinatario, string assunto, string corpo, CancellationToken cancellationToken = default);
        Task SendOrdemServicoStatusAsync(long ordemServicoId, string novoStatus, string? destinatario = null, CancellationToken cancellationToken = default);
    }
}
