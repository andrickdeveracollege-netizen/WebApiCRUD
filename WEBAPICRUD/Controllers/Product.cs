using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WEBAPICRUD.Models;

namespace WEBAPICRUD.Controllers
{
    [Route("products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        public static List<Products> _products = new List<Products>();

        public ProductController()
        {

        }

        [HttpPost]
        public ActionResult AddProduct(Products product)
        {
            _products.Add(product);
            return Created();
        }

        [HttpPut("{id}")]
        public ActionResult EditProduct(int id, Products newProduct)
        {
            var product = _products.Where(m => m.ProductId == id).FirstOrDefault();

            if (product == null)
            {
                return NotFound();
            }

            product = newProduct;
            return Ok(product);
        }

        [HttpDelete("{id}")]
        public ActionResult DeleteProduct(int id)
        {
            var product = _products.Where(m => m.ProductId == id).FirstOrDefault();

            if (product == null)
            {
                return NotFound();
            }

            _products.Remove(product);
            return Ok();
        }

        [HttpGet]
        public List<Products> GetProducts()
        {
            return _products;
        }

        [HttpGet("{id}")]
        public ActionResult<Products> GetProduct(int id)
        {
            var product = _products.Where(m => m.ProductId == id).FirstOrDefault();

            if (product == null)
            {
                return NotFound();
            }

            return product;
        }
    }
}