using GerenciamentoAlmoxarifado.Bussiness.Interfaces.IServices;
using GerenciamentoAlmoxarifado.DTOs;
using GerenciamentoAlmoxarifado.DTOs.Filters;
using GerenciamentoAlmoxarifado.Entities;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoAlmoxarifado.Controllers
{
    [ApiController]
    [Route("[controller]")]
    public class ProductController : ControllerBase
    {
        private IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpPost("GetProducts")]
        public IActionResult GetProducts([FromBody] FilterBase filter)
        {
            try
            {
                Paginator<string> products = _productService.GetProducts(filter);
                return Ok(products);
            } 
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("AddStock")]
        public IActionResult AddStock([FromBody] Guid Id, int addStock)
        {
            try
            {
                _productService.AddStock(Id, addStock);
                return Ok();
            } 
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("RemoveStock")]
        public IActionResult RemoveStock([FromBody] Guid Id, int removeStock)
        {
            try
            {
                _productService.RemoveStock(Id, removeStock);
                return Ok();
            } 
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("Create")]
        public IActionResult CreateProduct([FromBody] CreateProductDTO newProduct)
        {
            try
            {
                _productService.CreateProduct(newProduct);
                return Ok();
            } 
            catch(Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
