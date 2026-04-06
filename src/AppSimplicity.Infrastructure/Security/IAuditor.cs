using Microsoft.EntityFrameworkCore;

namespace Infrastructure
{
    public interface IAuditor
    {
        void AuditChanges(DbContext db);
    }
}
