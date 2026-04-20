using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Rewrite;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.UseRewriter(new RewriteOptions().AddRedirect("tasks/(.*)", "todos/$1"));

app.Use(async (context, next) =>
{
    Console.WriteLine($"Request: {context.Request.Method} {context.Request.Path}");
    await next(context);
    Console.WriteLine($"Response: {context.Response.StatusCode}");
});

var todos = new List<Todo>();

app.MapDelete("/todos/{id}", (int id) =>
{
    todos.RemoveAll(t => t.Id == id);
    return TypedResults.NoContent();
});

app.MapGet("/todos", () => todos);

app.MapGet("/todos/{id}", Results<Ok<Todo>, NotFound> (int id) =>
{
    var targetTodo = todos.SingleOrDefault(t => t.Id == id);
    return targetTodo is not null ? TypedResults.Ok(targetTodo) : TypedResults.NotFound();
});

app.MapPut("/todos/{id}", Results<NoContent, NotFound> (int id, Todo updatedTodo) =>
{
    var existingTodo = todos.SingleOrDefault(t => t.Id == id);
    if (existingTodo is null)
    {
        return TypedResults.NotFound();
    }
    todos.Remove(existingTodo);
    todos.Add(updatedTodo with { Id = id });
    return TypedResults.NoContent();
});

app.MapPost("/todos", (Todo task) =>
{
    todos.Add(task);
    return TypedResults.Created("/todos/{id}", task);
});


app.Run();
public record Todo(int Id, string Name, DateTime DueDate, bool IsCompleted);
