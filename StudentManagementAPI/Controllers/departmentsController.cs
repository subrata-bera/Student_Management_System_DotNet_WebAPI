using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class departmentsController : ControllerBase
    {
        private readonly string _connectionString;

        public departmentsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }
        [HttpGet]
        public IActionResult getDept()
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            List<departments> dept = new List<departments>();
            try
            {
                conn.Open();
                string q = "select * from departments";
                SqlCommand cmd = new SqlCommand(q, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    dept.Add(new departments()
                    {
                        id = Convert.ToInt32(reader["id"]),
                        name = reader["name"].ToString()
                    });
                }
                return Ok(dept);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "something went wrong.",
                    error = ex.Message
                });
            }
            finally { conn.Close(); }
        }
    }
}
