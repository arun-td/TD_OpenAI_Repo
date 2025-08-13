using NL2SQL.Models;
using NL2SQL.Service;
using Microsoft.AspNetCore.Mvc;
using System.Runtime.CompilerServices;

namespace NL2SQL.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class NL2SQLController : Controller
    {
        private readonly SemanticKernelService _skService;
        private readonly IConfiguration _configuration;

        public NL2SQLController(SemanticKernelService skService, IConfiguration configuration)
        {
            _skService = skService;
            _configuration = configuration;
        }

       

        [HttpPost("generate")]
        public async Task<IActionResult> GenerateSql([FromBody] SQLRequestDTO req)
        {

            //generate sql
            var sql = await _skService.GenerateSqlFromNLAsync(req);

            //get data
            var connectionString = _configuration.GetConnectionString("DBConnection");
            string jsonResult = SQLDataService.ExecuteQueryAsJson(connectionString, sql);

            if (string.IsNullOrEmpty(jsonResult))
            {
              
                return Ok(new { message = "No data found." });
            }

            //get result
            var result = await _skService.GenerateSqlToNLAsync(req, jsonResult);

            return Ok(new { message = result });
        }
    }
}
