
namespace StudentRecordService.Models
{
    public class StudentRecord
    {
        public int RollNumber { get; set; }

        public string FullName { get; set; } = string.Empty;

        public string Department { get; set; } = string.Empty;

        public int Semester { get; set; }
    }
}
