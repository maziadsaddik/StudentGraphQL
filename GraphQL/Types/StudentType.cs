using GraphQL.Types;
using StudentGraphQL.Models;

namespace StudentGraphQL.GraphQL.Types
{
    public class StudentType : ObjectGraphType<Student>
    {
        public StudentType()
        {
            Field(x => x.Id);
            Field(x => x.FirstName);
            Field(x => x.LastName);
            Field(x => x.Email);
            Field(x => x.Age);
        }
    }
}