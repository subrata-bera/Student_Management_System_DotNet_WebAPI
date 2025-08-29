using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Data.SqlTypes;
using Microsoft.Data.SqlClient;
using StudentManagementAPI.Models;

namespace StudentManagementAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class studentsController : ControllerBase
    {
        private readonly string _connectionString;

        public studentsController(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        [HttpGet]
        public IActionResult getAllStudents()
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            List<studentsModel> students = new List<studentsModel>();
            try
            {
                conn.Open();
                string q = "select s.id, s.name as studentName, s.phone, s.email, d.name as departmentName from students as s join departments as d on s.departmentId = d.id";
                SqlCommand cmd = new SqlCommand(q, conn);
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    students.Add(new studentsModel()
                    {
                        id = Convert.ToInt32(reader["id"]),
                        Name = reader["studentName"].ToString(),
                        phone = reader["phone"].ToString(),
                        email = reader["email"].ToString(),
                        department = reader["departmentName"].ToString()
                    });
                }
                return Ok(students);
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
        [HttpGet("{id}")]
        public IActionResult getOneStudent(int id)
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            studentsModel student = new studentsModel();
            try
            {
                conn.Open();
                string q = "select s.id, s.name as studentName, s.phone, s.email, d.name as departmentName from students as s join departments as d on s.departmentId = d.id where s.id = @id";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    student.id = Convert.ToInt32(reader["id"]);
                    student.Name = reader["studentName"].ToString();
                    student.phone = reader["phone"].ToString();
                    student.email = reader["email"].ToString();
                    student.department = reader["departmentName"].ToString();

                }
                return Ok(student);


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
        [HttpPost]
        public IActionResult addStudent([FromBody] studentsModel student)
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            try
            {
                conn.Open();
                string q = "insert into students (name, email, phone, departmentId) values (@name, @email, @phone, @dept)";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@name", student.Name);
                cmd.Parameters.AddWithValue("@email", student.email);
                cmd.Parameters.AddWithValue("@phone", student.phone);
                cmd.Parameters.AddWithValue("@dept", student.departmentId);
                int rows = cmd.ExecuteNonQuery();
                if (rows > 0) return Ok(new
                {
                    message = "students inserted successfully"
                });
                else return StatusCode(500, new
                {
                    message = "failed to insert student."
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    message = "something went wrong",
                    error = ex.Message
                });
            }
            finally { conn.Close(); }
        }
        [HttpPut("{id}")]
        public IActionResult updateStudent(int id, [FromBody] studentsModel student)
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            try
            {
                conn.Open();
                string q = "update students set name = @name, email = @email, phone = @phone, departmentId = @dept where id = @id";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@name", student.Name);
                cmd.Parameters.AddWithValue("@email", student.email);
                cmd.Parameters.AddWithValue("@phone", student.phone);
                cmd.Parameters.AddWithValue("@dept", student.departmentId);
                cmd.Parameters.AddWithValue("@id", id);
                int row = cmd.ExecuteNonQuery();

                if (row > 0) return Ok(new
                {
                    message = "student updated successfull."
                });
                else return NotFound(new
                {
                    message = "student not found."
                });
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
        [HttpDelete("{id}")]
        public IActionResult deleteStudent(int id)
        {
            SqlConnection conn = new SqlConnection(_connectionString);
            try
            {
                conn.Open();
                string q = "delete from students where id = @id";
                SqlCommand cmd = new SqlCommand(q, conn);
                cmd.Parameters.AddWithValue("@id", id);
                int row = cmd.ExecuteNonQuery();
                if (row > 0) return Ok(new
                {
                    message = "student deleted successfully"
                });
                else return NotFound(new
                {
                    message = "student not found."
                });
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
