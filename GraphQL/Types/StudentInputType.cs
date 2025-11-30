using GraphQL.Types;
using StudentGraphQL.Models;

namespace StudentGraphQL.GraphQL.Types
{
    public class StudentInputType : InputObjectGraphType<Student>
    {
        public StudentInputType()
        {
            Field(x => x.FirstName);
            Field(x => x.LastName);
            Field(x => x.Email);
            Field(x => x.Age);
        }
    }
}