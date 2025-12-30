using Microsoft.EntityFrameworkCore;
using Prueba.Aplication.Interfaces.Repository;
using Prueba.Data.Context;
using Prueba.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prueba.Data.Repository
{
    public class ProductoRepository : IProductoRepository
    {
        private DBContext _context;
        public ProductoRepository(DBContext context)
        {
            _context = context;
        }
        public async Task<Producto> Crear( Producto Entity )
        {
           var producto =  await  _context.Products.AddAsync(Entity);
            return Entity;
        }
        public async Task SaveChanges()
        {
            await _context.SaveChangesAsync();
        }
        public async Task Deletear(int id)
        {
           _context.Products.Remove( await ObtenerPorId(id));
        }

        public async Task Editar(int id, Producto Entity)
        {
            var productoExistente = await ObtenerPorId(id);
            if (productoExistente != null) { }
            {
                productoExistente.Nombre = Entity.Nombre;
                productoExistente.Precio = Entity.Precio;
                productoExistente.Stock = Entity.Stock;
                _context.Entry(productoExistente).State = Microsoft.EntityFrameworkCore.EntityState.Modified;
            }
        }

        public async Task<List<Producto>> Listar()
        {
            return await _context.Products.ToListAsync();
        }

        public async Task<Producto> ObtenerPorId(int id)
        {
            return await _context.Products.FindAsync(id);
        }
    }
}
