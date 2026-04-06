using System;

namespace Infrastructure.MultiTenancy
{
    public class Tenant
    {
        public int TenantId { get; set; } = 0;
        public string Name { get; set; } = "NO TENANT CONTEXT";
        public Guid TenantKey { get; set; } = Guid.Empty;
    }
}
