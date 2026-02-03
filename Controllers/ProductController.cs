using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Market.DTO;
using Market.Models;
using System.Security.Cryptography.X509Certificates;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Authorization;

namespace Market.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {

        MRcontext context;
        public ProductController(MRcontext _MRContext)
        {
            context = _MRContext;
        }

        [HttpGet]
        public IActionResult GetAllProdducts()
        {
           List<Products> Productlist = context.Products.ToList();

            return Ok(Productlist);

        }


        [HttpGet("{title}")]
        public IActionResult GetBytitle(string title)
        {
            Products Prod = context.Products.FirstOrDefault(p => p.Title == title);
            if (title == null)
            {
                return NotFound();
            }

            return Ok(Prod);

        }

        [HttpGet("{Category}")]
        public IActionResult GetByCategory(string category)
        {
           
            Products Prod = context.Products.FirstOrDefault(p => p.Category == category);
            if (category == null)
            {
                return NotFound();
            }

            return Ok(Prod);

        }
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public IActionResult AddProd(Products prod)
        {
            
            context.Products.Add(prod);
            context.SaveChanges();
            return CreatedAtAction(" Get By title", new { title = prod.Title });

        }
        [Authorize(Roles = "Admin")]
        [HttpPut("{id}")]
        public IActionResult UpdateProd(int id,Products prodFromRequest)
        {
            Products ProdFromDB = context.Products.FirstOrDefault(p =>p.Id== id);
            if (ProdFromDB == null)
            {
                return NotFound();
            }
            
                ProdFromDB.Title = prodFromRequest.Title;
                ProdFromDB.Price = prodFromRequest.Price;
                ProdFromDB.Count = prodFromRequest.Count;
                ProdFromDB.Category = prodFromRequest.Category;
                ProdFromDB.ImageUrl = prodFromRequest.ImageUrl;
                ProdFromDB.Description = prodFromRequest.Description;
                context.SaveChanges();
                return Ok();

                       

        }

        [Authorize(Roles = "Admin")]
        [HttpDelete]
        public IActionResult DeleteProd(string title)
        {
            Products prod = context.Products.FirstOrDefault(p =>p.Title == title);
            if (prod == null)
            
            {
                return NotFound();
            }
            context.Remove(prod);
            context.SaveChanges();
            return Ok();

        }
    }
}