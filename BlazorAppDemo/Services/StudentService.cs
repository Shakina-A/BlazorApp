using BlazorAppDemo.Models;

namespace BlazorAppDemo.Services
{
    public class StudentService
    {
        private List<Student> students = new List<Student>();
        public List<Student> GetStudents()
        {
            return students;
        }

        public void AddStudent(Student student)
        {
            student.Id = students.Count + 1;
            students.Add(student);
            Console.WriteLine("Student added " + student.Course);
        }
    }
}