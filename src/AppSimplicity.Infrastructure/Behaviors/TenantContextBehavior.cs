//using Infrastructure.MultiTenancy;
//using MediatR;

//namespace Infrastructure.Behaviors
//{
//    public class TenantContextBehavior<TRequest, TResponse>(ITenantContext context)
//        : IPipelineBehavior<TRequest, TResponse>
//    {
//        public Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
//        {
//            if (request is ITenantEntity tenantEntity)
//            {
//                tenantEntity.TenantId = context.Tenant.TenantId;
//            }

//            return next();
//        }
//    }
//}