using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Core.Entities;
using Core.Interfaces;
using Core.Specifications;
using Infrastructure.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace API.Controllers
{
    [ApiController]
    [Route("api/[Controller]")]
    public class ProductsController(IGenericRepository<Product> repo): ControllerBase
    {
        // private readonly StoreContext context;
        // public ProductsController(StoreContext context)
        // {
        //    this.context=context;
        // }


        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<Product>>> GetProducts(string ? brand,string ? type,string ? sort)
        {

            var spec = new ProductSpecification(brand, type, sort);

            var products = await repo.ListAsync(spec);
            
            return Ok(products);
        }

        [HttpGet("{id:int}")]  //api/products/id
         public async Task<ActionResult<Product>> GetProduct(int id)
        {
           
            var product= await repo.GetByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }

            return product;
            
        } 

        [HttpPost]
        public async Task<ActionResult<Product>> CreateProduct(Product product)
        {
            repo.Add(product);
            if( await repo.SaveAllAsync())
            {
                return CreatedAtAction("GetProduct", new {id=product.Id}, product);
            }

            return BadRequest("Cannot create this product");
        }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> UpdateProduct(int id, Product product)
    {
        if(product.Id!=id || !ProductExists(id)) return BadRequest("Cannot update this product");

        repo.Update(product);

            if( await repo.SaveAllAsync())
            {
                return NoContent();
            }

            return BadRequest("Cannot update this product");
        

    }

    private bool ProductExists(int id)
    {
        return repo.Exists(id);
    }

   
    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteProduct(int id)
    {
       var product=await repo.GetByIdAsync(id);

            if (product == null)
            {
                return NotFound();
            }

            repo.Remove(product);
            // await repo.SaveChangesAsync();
            if( await repo.SaveAllAsync())
            {
                return NoContent();
            }

            return BadRequest("Cannot Delete this product");
    }

        [HttpGet("brands")]
         public async Task<ActionResult<IReadOnlyList<string>>> GetBrands()
        {

            //TODO : Implement logic to retrieve brands from the database
            var spec = new BrandListSpecification();
            var brands = await repo.ListAsync(spec);
            return Ok(brands);
        }

        [HttpGet("types")]
        public async Task<ActionResult<IReadOnlyList<string>>> GetTypes()
        {
            //TODO : Implement logic to retrieve types from the database
            var spec = new TypeListSpecification();
            var types = await repo.ListAsync(spec);
            return Ok(types);
        }

    
  }
  
}