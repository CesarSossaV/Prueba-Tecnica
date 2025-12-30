using Prueba.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba.Aplication.Interfaces.Repository
{
    public interface IProductoRepository
    {
        Task<List<Producto>> Listar();
        Task<Producto> ObtenerPorId(int id);
        Task SaveChanges();
        Task<Producto> Crear( Producto Entity );
        Task Editar( int id,Producto Entity);
        Task Deletear(int id);
    }
}
