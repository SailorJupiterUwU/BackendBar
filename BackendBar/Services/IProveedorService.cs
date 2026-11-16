using BackendBar.Models;

namespace BackendBar.Services
{
    public interface IProveedorService
    {
        Task<Proveedor> AddProveedor(Proveedor proveedor);
    }
}
