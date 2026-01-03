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
    public class TRELATIONController : Controller
    {
        private readonly TrelationBll bll;

        public TRELATIONController(TrelationBll bll)
        {
            this.bll = bll;
        }

        [HttpGet("child/{parentId}")]
        public IActionResult GETChild(long parentId)
        {
            return Ok(bll.GETChild(parentId));
        }

        [HttpGet("parent/{childId}")]
        public IActionResult GETParent(long childId)
        {
            return Ok(bll.GETParent(childId));
        }

        [HttpPost]
        public IActionResult POST(TrelationBlo relation)
        {
            var result = bll.POST(relation);
            return result ? Ok("Зависимость успешно создано") : BadRequest("Не удалось создать зависимость");
        }

        [HttpDelete("{parentId}/{childId}")]
        public IActionResult DELETE(long parentId, long childId) {
            var result = bll.DELETE(parentId, childId);
            return result ? Ok("Зависимость успешно удалена") : NotFound("Зависимость не найдена");
        }
    }
}
