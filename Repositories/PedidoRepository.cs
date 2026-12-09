using Microsoft.Data.SqlClient;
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

    public async Task<List<Pedido>> GetAllAsync()
    {
        var pedidos = new List<Pedido>();

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT Id, Cliente, Importe, Cantidad FROM Pedidos";
            using (var command = new SqlCommand(query, connection))
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    while (await reader.ReadAsync())
                    {
                        var pedido = new Pedido
                        {
                            Id = reader.GetInt32(0),
                            Cliente = reader.GetString(1),
                            Importe = reader.GetDecimal(2),
                            Cantidad = reader.GetInt32(3)
                            
                        };

                        pedidos.Add(pedido);
                    }
                }
            }
        }
        return pedidos;
    }

    public Task<List<Pedido>> GetByClienteAsync(string cliente)
    {
        throw new NotImplementedException();
    }

    public async Task<Pedido?> GetByIdAsync(int id)
    {
        Pedido? pedido = null;

        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "SELECT Id, Cliente, Importe, Cantidad FROM Pedidos WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                using (var reader = await command.ExecuteReaderAsync())
                {
                    if (await reader.ReadAsync())
                    {
                        pedido = new Pedido
                        {
                            Id = reader.GetInt32(0),
                            Cliente = reader.GetString(1),
                            Importe = reader.GetDecimal(2),
                            Cantidad = reader.GetInt32(3)
                        };
                    }
                }
            }
        }
        return pedido;
    }

    public Task<bool> UpdateAsync(Pedido pedido)
    {
        throw new NotImplementedException();
    }
}