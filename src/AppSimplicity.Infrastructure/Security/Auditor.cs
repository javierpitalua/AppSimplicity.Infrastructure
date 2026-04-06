using Infrastructure.MultiTenancy;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Security;

public class Auditor : IAuditor
    {
        private readonly IUserSessionProvider _userContext;
        private readonly int _tenantId;

        public Auditor(IUserSessionProvider userContext, ITenantContext tenantContext)
        {
            _userContext = userContext;
            _tenantId = tenantContext.Tenant.TenantId;
        }

        public void AuditChanges(DbContext db)
        {
            var entries = db.ChangeTracker.Entries();
            foreach (var entry in entries.Where(x => x.State == EntityState.Added))
            {
                var entity = entry.Entity;
                if (entity is IAuditable auditable)
                {
                    auditable.CreatedBy = _userContext.CurrentUser?.Identity;
                    auditable.CreatedOn = DateTimeOffset.UtcNow;
                }
                    
                if (entity is ISoftDeletable deactivable)
                {
                    deactivable.Active = true;
                }

                if (entity is ITenantEntity tenantEntity)
                {
                    tenantEntity.TenantId = _tenantId;
                }
            }

            foreach (var entry in entries.Where(x => x.State == EntityState.Modified))
            {
                if (!(entry.Entity is IAuditable auditable)) continue;
                auditable.ModifiedBy = _userContext.CurrentUser?.Identity;
                auditable.ModifiedOn = DateTimeOffset.UtcNow;
            }

            foreach (var entry in entries.Where(x => x.State == EntityState.Deleted))
            {
                if (!(entry.Entity is ISoftDeletable deactivable)) continue;
                entry.State = EntityState.Unchanged;
                deactivable.Active = false;
                deactivable.DeactivatedBy = _userContext.CurrentUser?.Identity;
                deactivable.DeactivatedOn = DateTime.UtcNow;
            }
        }
    }