using UserManagementAPI;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Register logging middleware
app.UseMiddleware<RequestResponseLoggingMiddleware>();

var users = new List<User>()
{
  new () { Id = 1, Name = "Alice" },
  new () { Id = 2, Name = "Bob" }
};

app.MapGet("/api/users", () => Results.Ok(users));
app.MapGet("/api/users/{id:int}", (int id) =>
{
  var user = users.Find(u => u.Id == id);
  return user is null ? Results.NotFound() : Results.Ok(user);
});
app.MapPost("/api/users", (User user) =>
{
  users.Add(user);
  return Results.Created($"/api/users/{user.Id}", user);
});
app.MapPut("/api/users/{id:int}", (int id, User updated) =>
{
  var index = users.FindIndex(u => u.Id == id);
  if (index == -1) return Results.NotFound();
  users[index] = updated;
  return Results.NoContent();
});
app.MapDelete("/api/users/{id:int}", (int id) =>
{
  var index = users.FindIndex(u => u.Id == id);
  if (index == -1) return Results.NotFound();
  users.RemoveAt(index);
  return Results.NoContent();
});

app.Run();

public class User
{
  public int Id { get; set; }
  public string Name { get; set; }
}