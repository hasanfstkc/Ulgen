using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Npgsql;
using System.Text;

namespace Ulgen.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TestsController : ControllerBase
    {
        private readonly NpgsqlDataSource _dataSource;
        public TestsController(NpgsqlDataSource dataSource)
        {
            _dataSource = dataSource;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var results = new List<string>(10);
            const string sql = @"SELECT ""RawPayload"" FROM ""RawLogs"" LIMIT 10;";
            await using var connection = await _dataSource.OpenConnectionAsync();
            await using var command = new NpgsqlCommand(sql, connection);
            await using var reader = await command.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var payload = (byte[])reader[0];
                results.Add(Encoding.UTF8.GetString(payload));
            }
            return Ok(results);
        }
    }
}
