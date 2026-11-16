
using BackendBar.Interfaces;
using BackendBar.Models;

namespace BackendBar.Services
{
    public class ProveedorService : IProveedorService
    {
        private readonly IProveedorRepository _proveedorRepository;

        public ProveedorService(IProveedorRepository proveedorRepository)
        {
            _proveedorRepository = proveedorRepository;
        }

        public async Task<Proveedor> AddProveedor(Proveedor proveedor)
        {
            var newProveedor = new Proveedor
            {
                Nombre = proveedor.Nombre,
                Telefono = proveedor.Telefono,
                Activo = proveedor.Activo
            };

            await _proveedorRepository.addProveedor(newProveedor);

            return newProveedor;
        }
    }
}
