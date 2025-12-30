using Prueba.Aplication.DTOs.Producto;
using Prueba.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba.Aplication.Interfaces.Service
{
    public interface IProductoService
    {
        Task<List<ProductoDto>> GetProductos();
        Task<ProductoDto> GetProductoById(int id);
        Task<ProductoDto> NewProducto(ProductoCreateDto productoDto);
        Task DeleteProductoById(int id);
        Task UpdateProducto(int id, ProductoUpdateDto producto);
    }
}
