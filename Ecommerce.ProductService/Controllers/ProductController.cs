using Ecommerce.Model;
using Ecommerce.ProductService.Data;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;

namespace Ecommerce.ProductService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController(ProductDBContext dbcontext) : ControllerBase
    {
        [HttpGet]
        public async Task<List<ProductsModel>> GetProductsAsync()
        {
           List<ProductsModel> Products=await dbcontext.Products.ToListAsync();
            return  Products;


        }

           [HttpGet("{id}")]    
           public async Task<ActionResult<ProductsModel>> GetProductByIdAsync(int id)
        {
            ProductsModel product=new ProductsModel();
            product=await dbcontext.Products.FindAsync(id);
            return product;
        }
    }
}
