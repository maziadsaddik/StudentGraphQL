using GraphQL;
using GraphQL.Types;
using StudentGraphQL.GraphQL.Types;
using StudentGraphQL.Services;

namespace StudentGraphQL.GraphQL.Queries
{
    public class StudentQuery : ObjectGraphType
    {
        public StudentQuery(IStudentService studentService)
        {
            Field<ListGraphType<StudentType>>("students")
                .ResolveAsync(async context => await studentService.GetAllStudentsAsync());

            Field<StudentType>("student")
                .Argument<IntGraphType>("id")
                .ResolveAsync(async context =>
                {
                    var id = context.GetArgument<int>("id");
                    return await studentService.GetStudentByIdAsync(id);
                });
        }
    }
}