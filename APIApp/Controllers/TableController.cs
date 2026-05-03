using BLL.DTOs;
using BLL.Services;
using Microsoft.AspNetCore.Mvc;

namespace APIApp.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TableController : ControllerBase
    {
        TableService service;
        public TableController(TableService service)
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
        public IActionResult Create(TableDTO t)
        {
            var res = service.Create(t);
            if (res)
                return Ok(res);
            else
                return BadRequest(res);
        }

        [HttpPost("update")]
        public IActionResult Update(TableDTO t)
        {
            var res = service.Update(t);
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
