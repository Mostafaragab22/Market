using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Market.DTO;
using Market.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;

namespace Market.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly MRcontext context;

        public OrderController(MRcontext _MRcontext)
        {
            context = _MRcontext;
        }
        [HttpGet("Details")]
        public ActionResult<List<OrdWithProdDTO>> GEtDEptDetails()
        {
            List<Orders> deptlist =
                context.Orders.Include(d => d.Product).ToList();
            List<OrdWithProdDTO> deptListDto =
                new List<OrdWithProdDTO>();

            foreach (Orders item in deptlist)
            {
                OrdWithProdDTO deptDto = new OrdWithProdDTO();
                deptDto.ProdID = item.Num;
                

                
                

                deptListDto.Add(deptDto);
            }
            return deptListDto;

        }

        [HttpGet]
        public IActionResult AllOrders()
        {
            var orders = context.Orders.ToList();
            return Ok(orders);
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var order = context.Orders.FirstOrDefault(o => o.Num == id);
            if (order == null)
                return NotFound();

            return Ok(order);
        }

        [HttpPost]
        public IActionResult PostOrder(Orders order)
        {
            context.Orders.Add(order);
            context.SaveChanges();

            return CreatedAtAction(nameof(GetOrder), new { id = order.Num }, order);
        }

        [HttpPut("{id}")]
        public IActionResult PutOrder(int id, Orders orderFromReq)
        {
            var orderFromDB = context.Orders.FirstOrDefault(o => o.Num == id);
            if (orderFromDB == null)
                return NotFound();

            
            orderFromDB.Quantity = orderFromReq.Quantity;
            orderFromDB.Status = orderFromReq.Status;
            orderFromDB.Date = orderFromReq.Date;
            orderFromDB.UserID = orderFromReq.UserID;
            orderFromDB.UserName = orderFromReq.UserName;
            orderFromDB.Product = orderFromReq.Product;

            context.SaveChanges();

            return NoContent(); 
        }

        [HttpDelete("{id}")]
        public IActionResult DeleteOrder(int id)
        {
            var order = context.Orders.FirstOrDefault(o => o.Num == id);
            if (order == null)
                return NotFound();

            context.Orders.Remove(order);
            context.SaveChanges();

            return NoContent(); 
        }
    }
}
