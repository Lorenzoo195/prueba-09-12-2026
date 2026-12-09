using RetoPedidos.Models;
namespace RetoPedidos.Repositories;

public class PedidoRepository : IPedidoRepository
{
    private readonly string _connectionString;

    public PedidoRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public Task<int> AddAsync(Pedido pedido)
    {
        throw new NotImplementedException();
    }

    public Task<bool> DeleteAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<List<Pedido>> GetAllAsync()
    {
        throw new NotImplementedException();
    }

    public Task<List<Pedido>> GetByClienteAsync(string cliente)
    {
        throw new NotImplementedException();
    }

    public Task<Pedido?> GetByIdAsync(int id)
    {
        throw new NotImplementedException();
    }

    public Task<bool> UpdateAsync(Pedido pedido)
    {
        throw new NotImplementedException();
    }
}