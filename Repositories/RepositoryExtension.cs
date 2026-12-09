namespace RetoPedidos.Repositories;

public static class RepositoryExtensions
{
    public static IServiceCollection AddRepositories(this IServiceCollection services, string connectionString)
    {
        
        services.AddScoped<IPedidoRepository>(_ => new PedidoRepository(connectionString));
        
        return services;
    }
}
