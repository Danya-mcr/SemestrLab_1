using Microsoft.AspNetCore.Mvc;
using BLL;
using Blo;

namespace UIL.Controllers
{
    [ApiController]
    [Route("api/uil/[controller]")]
    public class TGROUPController : Controller
    {
        private readonly TgroupBll bll;

        public TGROUPController(TgroupBll bll)
        {
            this.bll = bll;
        }

        [HttpPost]
        public IActionResult POST([FromBody] TgroupBlo group)
        {
            var result = bll.POST(group);
            return result ? Ok("Группа успешно создана") : BadRequest("Не удалось создать группу");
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
            return result!=null ? Ok(result) : NotFound("Группа не найдена");
        }

        [HttpGet("last")]
        public IActionResult GETLast()
        {
            var result = bll.GETLast();
            return result != null ? Ok(result) : NotFound("Группа не найдена");
        }

        [HttpPut]
        public IActionResult PUT([FromBody] TgroupBlo group)
        {
            var result = bll.PUT(group);
            return result ? Ok("Группа успешно обновлена") : BadRequest("Не удалось обновить группу");
        }

        [HttpDelete("{id}")]
        public IActionResult DELETE(long id)
        {
            var result = bll.DELETE(id);
            return result ? Ok("Группа успешно удалена") : NotFound("Группа не найдена");
        }
    }
}
