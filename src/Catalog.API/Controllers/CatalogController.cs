using Catalog.API.Interfaces.Manager;
using Catalog.API.Models;
using CoreApiResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using System.Net;

namespace Catalog.API.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CatalogController : BaseController
    {
        private IProductManager _productManager;

        public CatalogController(IProductManager productManager)
        {
            _productManager = productManager;
        }


        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Product>), (int)HttpStatusCode.OK)]
        public IActionResult GetProductCategoryList()
        {
            try
            {
                var products = _productManager.GetAll();
                return CustomResult("Get data successfully", products);
            }
            catch (Exception ex)
            {
                return CustomResult(ex.Message, "Not Get any data", HttpStatusCode.BadRequest);
            }
        }


        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Product>), (int)HttpStatusCode.OK)]
        public IActionResult GetProductsByCategory(string catagoryName)
        {
            try
            {
                var products = _productManager.GetProductsByCategory(catagoryName);
                return CustomResult("Get data successfully", products);
            }
            catch (Exception ex)
            {
                return CustomResult(ex.Message, "Not Get any data", HttpStatusCode.BadRequest);
            }

        }

        [HttpGet]
        [ProducesResponseType(typeof(Product), (int)HttpStatusCode.OK)]
        public IActionResult GetProductById(string id)
        {
            try
            {
                var product = _productManager.GetFirstOrDefault(p => p.Id == id);
                if (product == null)
                {
                    return CustomResult("Product not found", "Product not found", HttpStatusCode.NotFound);
                }
                return CustomResult("Get data successfully", product);
            }
            catch (Exception ex)
            {
                return CustomResult(ex.Message, "Not Get any data", HttpStatusCode.BadRequest);
            }
        }

        [HttpPost]
        [ProducesResponseType(typeof(Product), (int)HttpStatusCode.Created)]
        public IActionResult CreateProduct([FromBody] Product product)
        {
            try
            {
                product.Id = ObjectId.GenerateNewId().ToString();
                bool isAdded = _productManager.Add(product);
                if (!isAdded)
                {
                    return CustomResult("Product not created", "Product not created", HttpStatusCode.BadRequest);
                }
                return CustomResult("Product created", product, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return CustomResult(ex.Message, "Product not created", HttpStatusCode.BadRequest);
            }
        }

        [HttpPut]
        [ProducesResponseType(typeof(Product), (int)HttpStatusCode.OK)]
        public IActionResult UpdateProduct([FromBody] Product product)
        {
            try
            {
                if(string.IsNullOrEmpty(product.Id))
                {
                    return CustomResult("Invalid product ID", "Invalid product ID", HttpStatusCode.BadRequest);
                }
                bool isUpdated = _productManager.Update(product.Id, product);
                if (!isUpdated)
                {
                    return CustomResult("Product not updated", "Product not updated", HttpStatusCode.BadRequest);
                }
                return CustomResult("Product updated", product, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return CustomResult(ex.Message, "Product not updated", HttpStatusCode.BadRequest);
            }
        }

        [HttpDelete]
        [ProducesResponseType(typeof(void), (int)HttpStatusCode.OK)]
        public IActionResult DeleteProduct(string id)
        {
            try
            {
                if(string.IsNullOrEmpty(id))
                {
                    return CustomResult("Invalid product ID", "Invalid product ID", HttpStatusCode.BadRequest);
                }
                bool isDeleted = _productManager.Delete(id);
                if (!isDeleted)
                {
                    return CustomResult("Product not deleted", "Product not deleted", HttpStatusCode.BadRequest);
                }
                return CustomResult("Product deleted", null, HttpStatusCode.OK);
            }
            catch (Exception ex)
            {
                return CustomResult(ex.Message, "Product not deleted", HttpStatusCode.BadRequest);
            }
        }
    }
}
