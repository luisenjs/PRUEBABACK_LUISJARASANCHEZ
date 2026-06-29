namespace PRUEBABACK_LUISJARASANCHEZ.Repositories.Cliente
{
    public interface IClienteRepository
    {
        List<Models.Cliente> ObtenerTodos();
        Models.Cliente CrearCliente(Models.Cliente cliente);
        Models.Cliente ActualizarCliente(Models.Cliente cliente);
    }
}
