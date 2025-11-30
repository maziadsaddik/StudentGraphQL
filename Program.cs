using GraphQL;
using GraphQL.Server.Ui.GraphiQL;
using StudentGraphQL.GraphQL.Mutations;
using StudentGraphQL.GraphQL.Queries;
using StudentGraphQL.GraphQL.Schemas;
using StudentGraphQL.GraphQL.Types;
using StudentGraphQL.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Register GraphQL services
builder.Services.AddSingleton<IStudentService, StudentService>();
builder.Services.AddSingleton<StudentType>();
builder.Services.AddSingleton<StudentInputType>();
builder.Services.AddSingleton<StudentQuery>();
builder.Services.AddSingleton<StudentMutation>();
builder.Services.AddSingleton<StudentSchema>();

builder.Services.AddGraphQL(b => b
    .AddSchema<StudentSchema>()
    .AddSystemTextJson()
);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseHttpsRedirection();

// Add GraphQL middleware
app.UseGraphQL<StudentSchema>();
app.UseGraphQLGraphiQL("/");

app.Run();