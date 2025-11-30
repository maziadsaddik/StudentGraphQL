using GraphQL;
using GraphQL.Types;
using StudentGraphQL.GraphQL.Mutations;
using StudentGraphQL.GraphQL.Queries;

namespace StudentGraphQL.GraphQL.Schemas
{
    public class StudentSchema : Schema
    {
        public StudentSchema(IServiceProvider serviceProvider, StudentQuery studentQuery, StudentMutation studentMutation)
            : base(serviceProvider)
        {
            Query = studentQuery;
            Mutation = studentMutation;
        }
    }
}