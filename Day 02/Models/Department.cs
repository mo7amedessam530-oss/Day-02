using System.Text.Json.Serialization;

namespace Day_02.Models
{
    public class Department
    {
        public int StID { get; set; }

        [JsonPropertyName("departmentName")]
        public string Name { get; set; } = string.Empty;

        [JsonIgnore]
        public ICollection<Course> Courses { get; set; }
            = new List<Course>();

        [JsonIgnore]
        public int NumberOfCourses => Courses.Count;
    }
}