using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemController : ControllerBase
    {
        MenuItemService service;
        public MenuItemController(MenuItemService service)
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
        public IActionResult Create(MenuItemDTO m)
        {
            var res = service.Create(m);
            if (res)
                return Ok(res);
            else
                return BadRequest(res);
        }

        [HttpPost("update")]
        public IActionResult Update(MenuItemDTO m)
        {
            var res = service.Update(m);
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
    }
}
