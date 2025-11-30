using GraphQL;
using GraphQL.Types;
using StudentGraphQL.GraphQL.Types;
using StudentGraphQL.Models;
using StudentGraphQL.Services;

namespace StudentGraphQL.GraphQL.Mutations
{
    public class StudentMutation : ObjectGraphType
    {
        public StudentMutation(IStudentService studentService)
        {
            Field<StudentType>("createStudent")
                .Argument<NonNullGraphType<StudentInputType>>("student")
                .ResolveAsync(async context =>
                {
                    var student = context.GetArgument<Student>("student");
                    return await studentService.CreateStudentAsync(student);
                });

            Field<StudentType>("updateStudent")
                .Argument<NonNullGraphType<IntGraphType>>("id")
                .Argument<NonNullGraphType<StudentInputType>>("student")
                .ResolveAsync(async context =>
                {
                    var id = context.GetArgument<int>("id");
                    var student = context.GetArgument<Student>("student");
                    return await studentService.UpdateStudentAsync(id, student);
                });

            Field<BooleanGraphType>("deleteStudent")
                .Argument<NonNullGraphType<IntGraphType>>("id")
                .ResolveAsync(async context =>
                {
                    var id = context.GetArgument<int>("id");
                    return await studentService.DeleteStudentAsync(id);
                });
        }
    }
}