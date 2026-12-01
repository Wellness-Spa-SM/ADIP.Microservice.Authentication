using Authentication.Domain.Models.Complex;

namespace Authentication.Domain.Interfaces
{
    public interface IAuditManager
    {
        Task WriteAsync(AuditWriteInfo data, CancellationToken cancellationToken);
    }
}
