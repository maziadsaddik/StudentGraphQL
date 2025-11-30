using StudentGraphQL.Models;
using StudentGraphQL.Services;
using Xunit;

namespace StudentGraphQL.Tests
{
    public class StudentServiceTests
    {
        [Fact]
        public async Task Should_Create_Student()
        {
            // Arrange
            var service = new StudentService();
            var student = new Student
            {
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@example.com",
                Age = 25
            };

            // Act
            var createdStudent = await service.CreateStudentAsync(student);

            // Assert
            Assert.NotNull(createdStudent);
            Assert.Equal("John", createdStudent.FirstName);
            Assert.Equal("Doe", createdStudent.LastName);
            Assert.Equal("john.doe@example.com", createdStudent.Email);
            Assert.Equal(25, createdStudent.Age);
        }

        [Fact]
        public async Task Should_Get_All_Students()
        {
            // Arrange
            var service = new StudentService();

            // Act
            var students = await service.GetAllStudentsAsync();

            // Assert
            Assert.NotNull(students);
            Assert.Equal(2, students.Count());
        }

        [Fact]
        public async Task Should_Get_Student_By_Id()
        {
            // Arrange
            var service = new StudentService();

            // Act
            var student = await service.GetStudentByIdAsync(1);

            // Assert
            Assert.NotNull(student);
            Assert.Equal(1, student.Id);
        }

        [Fact]
        public async Task Should_Update_Student()
        {
            // Arrange
            var service = new StudentService();
            var student = new Student
            {
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@example.com",
                Age = 23
            };

            // Act
            var updatedStudent = await service.UpdateStudentAsync(1, student);

            // Assert
            Assert.NotNull(updatedStudent);
            Assert.Equal("Jane", updatedStudent.FirstName);
            Assert.Equal("Smith", updatedStudent.LastName);
            Assert.Equal("jane.smith@example.com", updatedStudent.Email);
            Assert.Equal(23, updatedStudent.Age);
        }

        [Fact]
        public async Task Should_Delete_Student()
        {
            // Arrange
            var service = new StudentService();

            // Act
            var result = await service.DeleteStudentAsync(1);

            // Assert
            Assert.True(result);
        }
    }
}