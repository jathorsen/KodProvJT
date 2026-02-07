using Microsoft.AspNetCore.Mvc;
using KodProvJT.Services;

namespace KodProvJT.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DataController : Controller
    {
        private DataReader _dataReader;
        public DataController(DataReader dataReader)
        {
            _dataReader = dataReader;
        }

        // https://localhost:XXXX/api/data?limit=x
        [HttpGet]
        public IActionResult Get(int? limit)
        {
            var data = _dataReader.Read(limit);

            if(limit < 0)
            {
                return BadRequest();
            }

            if(data.Count == 0)
            {
                return NoContent();
            }

            return Ok(data);
        }
    }
}
