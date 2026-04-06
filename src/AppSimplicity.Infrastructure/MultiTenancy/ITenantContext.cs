namespace Infrastructure.MultiTenancy
{
    /// <summary>
    /// Inject this wherever you need to access the current tenant
    /// </summary>
    public interface ITenantContext
    {
        Tenant Tenant { get; }
    }
}
