using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        OrderService service;

        public OrderController(OrderService service)
        {
            this.service = service;
        }

        [HttpGet("all")]
        public IActionResult All()
        {
            var data = service.Get();
            return Ok(data);
        }

        [HttpGet("{id}")]
        public IActionResult Get(int id)
        {
            var data = service.Get(id);
            return Ok(data);
        }

        [HttpPost("create")]
        public IActionResult Create(OrderDTO o)
        {
            var res = service.Create(o);
            if (res)
                return Ok(res);
            else
                return BadRequest(res);
        }

        [HttpPost("update")]
        public IActionResult Update(OrderDTO o)
        {
            var res = service.Update(o);
            if (res)
                return Ok(res);
            else
                return BadRequest(res);
        }

        [HttpPost("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var res = service.Delete(id);
            if (res)
                return Ok(res);
            else
                return BadRequest(res);
        }


        [HttpGet("by-table/{tableId}")]
        public IActionResult GetByTable(int tableId)
        {
            var res = service.GetOrdersByTable(tableId);
            return Ok(res);
        }

        [HttpGet("by-menuitem/{menuItemId}")]
        public IActionResult GetByMenuItem(int menuItemId)
        {
            var res = service.GetOrdersByMenuItem(menuItemId);
            return Ok(res);
        }

        
        [HttpGet("total-billing")]
        public IActionResult TotalBilling()
        {
            var res = service.TotalBilling();
            return Ok(res);
        }

       
        [HttpGet("most-ordered-item")]
        public IActionResult MostOrderedMenuItem()
        {
            var res = service.MostOrderedMenuItem();
            return Ok(res);
        }

        
        [HttpGet("top-table")]
        public IActionResult TableWithMostOrders()
        {
            var res = service.TableWithMostOrders();
            return Ok(res);
        }
    }
}
