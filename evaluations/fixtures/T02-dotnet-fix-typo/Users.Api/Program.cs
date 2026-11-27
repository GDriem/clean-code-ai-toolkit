using System.Collections.Concurrent;
using System.Text.RegularExpressions;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var users = new ConcurrentDictionary<Guid, User>();

app.MapPost("/users", (RegisterUserRequest req) =>
{
    var res = Validate(req);
    if (res.Count > 0)
    {
        return Results.ValidationProblem(res);
    }

    var tmp = new User(Guid.NewGuid(), req.Email!.Trim().ToLowerInvariant(), req.DisplayName!.Trim(), req.Age!.Value, DateTime.UtcNow);
    foreach (var u in users.Values)
    {
        if (u.Email == tmp.Email)
        {
            return Results.Conflict(new { error = "Email already registered" });
        }
    }

    users[tmp.Id] = tmp;
    return Results.Created($"/users/{tmp.Id}", tmp);
});

app.MapGet("/users/{id:guid}", (Guid id) =>
{
    if (users.TryGetValue(id, out var tmp))
    {
        return Results.Ok(tmp);
    }

    return Results.NotFound();
});

app.MapGet("/users", () =>
{
    var res = new List<User>();
    foreach (var u in users.Values)
    {
        res.Add(u);
    }

    res.Sort((a, b) => a.CreatedAt.CompareTo(b.CreatedAt));
    return Results.Ok(res);
});

app.Run();

static Dictionary<string, string[]> Validate(RegisterUserRequest req)
{
    var res = new Dictionary<string, string[]>();

    if (req.Email == null || req.Email.Trim().Length == 0)
    {
        res["email"] = ["Email is required"];
    }
    else
    {
        var tmp = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.IgnoreCase);
        if (!tmp.IsMatch(req.Email.Trim()))
        {
            res["email"] = ["Inavlid email address"];
        }
        else if (req.Email.Trim().Length > 254)
        {
            res["email"] = ["Email is too long"];
        }
    }

    if (req.DisplayName == null || req.DisplayName.Trim().Length == 0)
    {
        res["displayName"] = ["Display name is required"];
    }
    else
    {
        if (req.DisplayName.Trim().Length < 2)
        {
            res["displayName"] = ["Display name is too short"];
        }

        if (req.DisplayName.Trim().Length > 50)
        {
            res["displayName"] = ["Display name is too long"];
        }
    }

    if (req.Age == null)
    {
        res["age"] = ["Age is required"];
    }
    else
    {
        if (req.Age < 13)
        {
            res["age"] = ["You must be at least 13 years old"];
        }

        if (req.Age > 130)
        {
            res["age"] = ["Age is not valid"];
        }
    }

    return res;
}

public sealed record RegisterUserRequest(string? Email, string? DisplayName, int? Age);

public sealed record User(Guid Id, string Email, string DisplayName, int Age, DateTime CreatedAt);

public partial class Program;
