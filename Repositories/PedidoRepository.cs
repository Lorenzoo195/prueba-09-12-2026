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

    public async Task<int> AddAsync(Pedido pedido)
    {
       /* using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "INSERT INTO Pedidos (Cliente, Importe, Cantidad) VALUES (@Cliente, @Importe, @Cantidad)";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Cliente", pedido.Cliente);
                command.Parameters.AddWithValue("@Importe", pedido.Importe);
                command.Parameters.AddWithValue("@Cantidad", pedido.Cantidad);

                await command.ExecuteNonQueryAsync();
            }
        }*/
        throw new NotImplementedException();
    }

    public async Task<bool> DeleteAsync(int id)
    {
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "DELETE FROM Pedidos WHERE Id = @Id";
            using (var command = new SqlCommand(query, connection))
            {
                command.Parameters.AddWithValue("@Id", id);

                await command.ExecuteNonQueryAsync();
            }
        }
        return true;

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

    public async Task<bool> UpdateAsync(Pedido pedido)
    {
        
        using (var connection = new SqlConnection(_connectionString))
        {
            await connection.OpenAsync();

            string query = "INSERT INTO Pedidos (Cliente, Importe, Cantidad) VALUES (@Cliente, @Importe, @Cantidad)";
                using (var command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@Cliente", pedido.Cliente);
                    command.Parameters.AddWithValue("@Importe", pedido.Importe);
                    command.Parameters.AddWithValue("@Cantidad", pedido.Cantidad);

                    await command.ExecuteNonQueryAsync();
                }
        } 
        return true;
    }  
   
    
}