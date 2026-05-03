using System;
using System.Linq;
using System.Web.Http;
using System.Web.Http.Cors;
using StudentCRUDApi.Models;
using System.Data.SqlClient;
using System.Data;

namespace StudentCRUDApi.Controllers
{
    [EnableCors(origins: "*", headers: "*", methods: "*")]
    [RoutePrefix("api/student")]
    public class StudentController : ApiController
    {
        StudentDBContext db = new StudentDBContext();

        //GET ALL 
        [HttpGet]
        [Route("getall")]
        public IHttpActionResult GetAll()
        {
            var students = db.Database.SqlQuery<Student>(
                "EXEC sp_studentCRUD @Action",
                new SqlParameter("@Action", SqlDbType.VarChar) { Value = "SELECT" }
            ).ToList();

            return Ok(students);
        }

        //GET BY ID
        [HttpGet]
        [Route("get/{id}")]
        public IHttpActionResult Get(int id)
        {
            var student = db.Database.SqlQuery<Student>(
                "EXEC sp_studentCRUD @Action, @Id",
                new SqlParameter("@Action", SqlDbType.VarChar) { Value = "SELECTBYID" },
                new SqlParameter("@Id", SqlDbType.Int) { Value = id }
            ).FirstOrDefault();

            if (student == null)
                return NotFound();

            return Ok(student);
        }

        //INSERT
        [HttpPost]
        [Route("add")]
        public IHttpActionResult Post([FromBody] Student student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", SqlDbType.VarChar) { Value = "INSERT" },
                new SqlParameter("@Id", SqlDbType.Int) { Value = DBNull.Value },
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = student.Name ?? (object)DBNull.Value },
                new SqlParameter("@Age", SqlDbType.Int) { Value = student.Age },
                new SqlParameter("@Course", SqlDbType.VarChar) { Value = student.Course ?? (object)DBNull.Value }
            };

            db.Database.ExecuteSqlCommand(
                "EXEC sp_studentCRUD @Action, @Id, @Name, @Age, @Course",
                parameters
            );

            return Ok(new { message = "Student Added Successfully" });
        }

        //UPDATE
        [HttpPut]
        [Route("update/{id}")]
        public IHttpActionResult Put(int id, [FromBody] Student student)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", SqlDbType.VarChar) { Value = "UPDATE" },
                new SqlParameter("@Id", SqlDbType.Int) { Value = id },
                new SqlParameter("@Name", SqlDbType.VarChar) { Value = student.Name ?? (object)DBNull.Value },
                new SqlParameter("@Age", SqlDbType.Int) { Value = student.Age },
                new SqlParameter("@Course", SqlDbType.VarChar) { Value = student.Course ?? (object)DBNull.Value }
            };

            int rows = db.Database.ExecuteSqlCommand(
                "EXEC sp_studentCRUD @Action, @Id, @Name, @Age, @Course",
                parameters
            );

            if (rows == 0)
                return NotFound();

            return Ok(new { message = "Student Updated Successfully" });
        }

        // DELETE
        [HttpDelete]
        [Route("delete/{id}")]
        public IHttpActionResult Delete(int id)
        {
            SqlParameter[] parameters = new SqlParameter[]
            {
                new SqlParameter("@Action", SqlDbType.VarChar) { Value = "DELETE" },
                new SqlParameter("@Id", SqlDbType.Int) { Value = id }
            };

            int rows = db.Database.ExecuteSqlCommand(
                "EXEC sp_studentCRUD @Action, @Id",
                parameters
            );

            if (rows == 0)
                return NotFound();

            return Ok(new { message = "Student Deleted Successfully" });
        }
    }
}