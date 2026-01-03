using BLL;
using Blo;
using Core;
using Dao.Entities;
using Mapper;
using Microsoft.AspNetCore.Mvc;

namespace UIL.Controllers
{
    [ApiController]
    [Route("api/uil/[controller]")]
    public class TPROPERTYController : Controller
    {
        private readonly TpropertyBll bll;

        public TPROPERTYController(TpropertyBll bll)
        {
            this.bll = bll;
        }

        [HttpPost]
        public IActionResult POST([FromBody] TpropertyBlo property)
        {
            var result = bll.POST(property);
            return result ? Ok("Свойсвто успешно создано") : BadRequest("Не удалось создать свойство");
        }

        [HttpGet]
        public IActionResult GET()
        {
            return Ok(bll.GET());
        }

        [HttpGet("{id}")]
        public IActionResult GET(long id)
        {
            var result = bll.GET(id);
            return result != null ? Ok(result) : NotFound("Свойство не найдено");
        }

        [HttpPut]
        public IActionResult PUT([FromBody] TpropertyBlo property)
        {
            var result = bll.PUT(property);
            return result ? Ok("Свойство успешно обновлено") : BadRequest("Не удалось обновить свойство");
        }

        [HttpDelete("{id}")]
        public IActionResult DELETE(long id)
        {
            var result = bll.DELETE(id);
            return result ? Ok("Свойство успешно удалено") : NotFound("Свойство не найдено");
        }
    }
}
