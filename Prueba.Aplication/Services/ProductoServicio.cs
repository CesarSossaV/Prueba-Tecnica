using Prueba.Aplication.DTOs.Producto;
using Prueba.Aplication.Interfaces.Repository;
using Prueba.Aplication.Interfaces.Messaging;
using AutoMapper;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Prueba.Aplication.Interfaces.Service;
using Prueba.Domain.Entities;
using Prueba.Domain.Messages;

namespace Prueba.Aplication.Services
{
    public class ProductoServicio : IProductoService
    {
        private readonly IProductoRepository _productoRepositorio;
        private readonly IMapper _mapper;
        private readonly IMessageQueueService _messageQueueService;

        public ProductoServicio(
            IProductoRepository productoRepo, 
            IMapper mapper,
            IMessageQueueService messageQueueService)
        {
            _productoRepositorio = productoRepo;
            _mapper = mapper;
            _messageQueueService = messageQueueService;
        }

        public async Task<List<ProductoDto>> GetProductos()
        {
            var productos = await _productoRepositorio.Listar();
            return _mapper.Map<List<ProductoDto>>(productos);
        }

        public async Task<ProductoDto?> GetProductoById(int id)
        {
            var producto = await _productoRepositorio.ObtenerPorId(id);
            return producto != null ? _mapper.Map<ProductoDto>(producto) : null;
        }

        public async Task<ProductoDto> NewProducto(ProductoCreateDto productoDto)
        {
            var producto = _mapper.Map<Producto>(productoDto);
            var productoCreado = await _productoRepositorio.Crear(producto);
            await _productoRepositorio.SaveChanges();
            // Publicar mensaje de creación
            await _messageQueueService.PublishAsync(new StockChangedMessage
            {
                ProductoId = productoCreado.ProductoID,
                NombreProducto = productoCreado.Nombre,
                StockAnterior = 0,
                StockNuevo = productoCreado.Stock,
                TipoOperacion = "CREATE",
                FechaHora = DateTime.Now
            });

            return _mapper.Map<ProductoDto>(productoCreado);
        }

        public async Task UpdateProducto(int id, ProductoUpdateDto productoDto)
        {
            var productoExistente = await _productoRepositorio.ObtenerPorId(id);
            
            if (productoExistente == null)
            {
                throw new KeyNotFoundException($"Producto con ID {id} no encontrado");
            }

            var stockAnterior = productoExistente.Stock;
            
            _mapper.Map(productoDto, productoExistente);
            await _productoRepositorio.Editar(id, productoExistente);
            await _productoRepositorio.SaveChanges();
            // Publicar mensaje SIEMPRE cuando se actualiza, pero especialmente si el stock cambió
            await _messageQueueService.PublishAsync(new StockChangedMessage
            {
                ProductoId = productoExistente.ProductoID,
                NombreProducto = productoExistente.Nombre,
                StockAnterior = stockAnterior,
                StockNuevo = productoExistente.Stock,
                TipoOperacion = "UPDATE",
                FechaHora = DateTime.Now
            });
        }

        public async Task DeleteProductoById(int id)
        {
            var producto = await _productoRepositorio.ObtenerPorId(id);
            
            if (producto == null)
            {
                throw new KeyNotFoundException($"Producto con ID {id} no encontrado");
            }

            // Publicar mensaje de eliminación ANTES de eliminar
            await _messageQueueService.PublishAsync(new StockChangedMessage
            {
                ProductoId = producto.ProductoID,
                NombreProducto = producto.Nombre,
                StockAnterior = producto.Stock,
                StockNuevo = 0,
                TipoOperacion = "DELETE",
                FechaHora = DateTime.Now
            });

            await _productoRepositorio.Deletear(id);
            await _productoRepositorio.SaveChanges();
        }
    }
}
