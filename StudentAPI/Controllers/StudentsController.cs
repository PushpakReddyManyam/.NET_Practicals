
using Microsoft.AspNetCore.Mvc;
using StudentAPI.Models;

namespace StudentAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        private static readonly List<StudentRecord> Records = new List<StudentRecord>
        {
            new StudentRecord
            {
                RollNumber = 101,
                FullName = "Rohan Sharma",
                Department = "Computer Engineering",
                Semester = 5
            },
            new StudentRecord
            {
                RollNumber = 102,
                FullName = "Priya Verma",
                Department = "Information Technology",
                Semester = 5
            },
            new StudentRecord
            {
                RollNumber = 103,
                FullName = "Karan Mehta",
                Department = "Electronics & Communication",
                Semester = 3
            }
        };

        // GET: api/Students
        [HttpGet]
        public ActionResult<IEnumerable<StudentRecord>> GetAll()
        {
            return Ok(Records);
        }

        // GET: api/Students/101
        [HttpGet("{rollNumber:int}")]
        public ActionResult<StudentRecord> GetByRollNumber(int rollNumber)
        {
            var student = Records.FirstOrDefault(
                s => s.RollNumber == rollNumber);

            if (student == null)
            {
                return NotFound(new
                {
                    message = $"No student found with roll number {rollNumber}."
                });
            }

            return Ok(student);
        }

        // POST: api/Students
        [HttpPost]
        public ActionResult<StudentRecord> Create(
            [FromBody] StudentRecord newStudent)
        {
            if (string.IsNullOrWhiteSpace(newStudent.FullName))
            {
                return BadRequest(new
                {
                    message = "FullName is required."
                });
            }

            if (Records.Any(s => s.RollNumber == newStudent.RollNumber))
            {
                return Conflict(new
                {
                    message = $"Roll number {newStudent.RollNumber} already exists."
                });
            }

            Records.Add(newStudent);

            return CreatedAtAction(
                nameof(GetByRollNumber),
                new { rollNumber = newStudent.RollNumber },
                newStudent);
        }

        // PUT: api/Students/101
        [HttpPut("{rollNumber:int}")]
        public IActionResult Update(
            int rollNumber,
            [FromBody] StudentRecord updatedStudent)
        {
            var existing = Records.FirstOrDefault(
                s => s.RollNumber == rollNumber);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = $"No student found with roll number {rollNumber}."
                });
            }

            existing.FullName = updatedStudent.FullName;
            existing.Department = updatedStudent.Department;
            existing.Semester = updatedStudent.Semester;

            return NoContent();
        }

        // DELETE: api/Students/101
        [HttpDelete("{rollNumber:int}")]
        public IActionResult Delete(int rollNumber)
        {
            var existing = Records.FirstOrDefault(
                s => s.RollNumber == rollNumber);

            if (existing == null)
            {
                return NotFound(new
                {
                    message = $"No student found with roll number {rollNumber}."
                });
            }

            Records.Remove(existing);

            return NoContent();
        }
    }
}
