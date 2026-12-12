using Catalog.API.Interfaces.Manager;
using Catalog.API.Models;
using CoreApiResponse;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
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
    }
}
