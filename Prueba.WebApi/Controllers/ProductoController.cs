using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Prueba.Aplication.DTOs.Common;
using Prueba.Aplication.DTOs.Producto;
using Prueba.Aplication.Interfaces.Service;

namespace Prueba.WebApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductoController : ControllerBase
    {
        private readonly IProductoService _productoService;

        public ProductoController(IProductoService productoService)
        {
            _productoService = productoService;
        }

        [HttpGet]
        public async Task<ActionResult<ResponseDto<List<ProductoDto>>>> GetProductos()
        {
            try
            {
                var productos = await _productoService.GetProductos();
                var response = ResponseDto<List<ProductoDto>>.SuccessResponse(productos, "Productos obtenidos exitosamente");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = ResponseDto<List<ProductoDto>>.ErrorResponse(
                    "Error al obtener los productos",
                    new List<string> { ex.Message }
                );
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<ResponseDto<ProductoDto>>> GetProducto(int id)
        {
            try
            {
                var producto = await _productoService.GetProductoById(id);

                if (producto == null)
                {
                    var notFoundResponse = ResponseDto<ProductoDto>.ErrorResponse($"Producto con ID {id} no encontrado");
                    return NotFound(notFoundResponse);
                }

                var response = ResponseDto<ProductoDto>.SuccessResponse(producto, "Producto obtenido exitosamente");
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = ResponseDto<ProductoDto>.ErrorResponse(
                    "Error al obtener el producto",
                    new List<string> { ex.Message }
                );
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPost]
        public async Task<ActionResult<ResponseDto<ProductoDto>>> CreateProducto([FromBody] ProductoCreateDto productoCreateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    var badRequestResponse = ResponseDto<ProductoDto>.ErrorResponse("Datos inválidos", errors);
                    return BadRequest(badRequestResponse);
                }

                var producto = await _productoService.NewProducto(productoCreateDto);
                var response = ResponseDto<ProductoDto>.SuccessResponse(producto, "Producto creado exitosamente");
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                var response = ResponseDto<ProductoDto>.ErrorResponse(
                    "Error al crear el producto",
                    new List<string> { ex.Message }
                );
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<ResponseDto<string>>> UpdateProducto(int id, [FromBody] ProductoUpdateDto productoUpdateDto)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                        .SelectMany(v => v.Errors)
                        .Select(e => e.ErrorMessage)
                        .ToList();
                    
                    var badRequestResponse = ResponseDto<string>.ErrorResponse("Datos inválidos", errors);
                    return BadRequest(badRequestResponse);
                }

                await _productoService.UpdateProducto(id, productoUpdateDto);
                var response = ResponseDto<string>.SuccessResponse("Producto actualizado exitosamente");
                return Ok(response);
            }
            catch (KeyNotFoundException)
            {
                var response = ResponseDto<string>.ErrorResponse($"Producto con ID {id} no encontrado");
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = ResponseDto<string>.ErrorResponse(
                    "Error al actualizar el producto",
                    new List<string> { ex.Message }
                );
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult<ResponseDto<string>>> DeleteProducto(int id)
        {
            try
            {
                await _productoService.DeleteProductoById(id);
                var response = ResponseDto<string>.SuccessResponse($"Producto con ID {id} eliminado exitosamente");
                return Ok(response);
            }
            catch (KeyNotFoundException)
            {
                var response = ResponseDto<string>.ErrorResponse($"Producto con ID {id} no encontrado");
                return NotFound(response);
            }
            catch (Exception ex)
            {
                var response = ResponseDto<string>.ErrorResponse(
                    "Error al eliminar el producto",
                    new List<string> { ex.Message }
                );
                return StatusCode(StatusCodes.Status500InternalServerError, response);
            }
        }
    }
}

