using StudentGraphQL.Models;

namespace StudentGraphQL.Services
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> _students;
        private int _nextId = 1;

        public StudentService()
        {
            _students = new List<Student>
            {
                new Student { Id = _nextId++, FirstName = "Ahmed", LastName = "Mohamed", Email = "ahmed@example.com", Age = 20 },
                new Student { Id = _nextId++, FirstName = "Fatima", LastName = "Ali", Email = "fatima@example.com", Age = 22 }
            };
        }

        public Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return Task.FromResult(_students.AsEnumerable());
        }

        public Task<Student?> GetStudentByIdAsync(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            return Task.FromResult(student);
        }

        public Task<Student> CreateStudentAsync(Student student)
        {
            student.Id = _nextId++;
            _students.Add(student);
            return Task.FromResult(student);
        }

        public Task<Student?> UpdateStudentAsync(int id, Student student)
        {
            var existingStudent = _students.FirstOrDefault(s => s.Id == id);
            if (existingStudent == null)
                return Task.FromResult<Student?>(null);

            existingStudent.FirstName = student.FirstName;
            existingStudent.LastName = student.LastName;
            existingStudent.Email = student.Email;
            existingStudent.Age = student.Age;

            return Task.FromResult<Student?>(existingStudent);
        }

        public Task<bool> DeleteStudentAsync(int id)
        {
            var student = _students.FirstOrDefault(s => s.Id == id);
            if (student == null)
                return Task.FromResult(false);

            _students.Remove(student);
            return Task.FromResult(true);
        }
    }
}