using Microsoft.AspNetCore.Mvc;
using UserManagementApi.Models;

namespace UserManagementApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private static readonly List<User> Users =
    [
        new User { Id = 1, FirstName = "Alice", LastName = "Johnson", Email = "alice@techhive.local", Role = "Admin", IsActive = true },
        new User { Id = 2, FirstName = "Bruno", LastName = "Silva", Email = "bruno@techhive.local", Role = "Developer", IsActive = true },
        new User { Id = 3, FirstName = "Carla", LastName = "Mendes", Email = "carla@techhive.local", Role = "Analyst", IsActive = false }
    ];

    private static int _nextId = 4;

    // GET: api/users
    [HttpGet]
    public ActionResult<IEnumerable<User>> GetAll([FromQuery] string? search = null)
    {
        if (string.IsNullOrWhiteSpace(search))
        {
            return Ok(Users);
        }

        var filtered = Users.Where(u =>
            u.FirstName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            u.LastName.Contains(search, StringComparison.OrdinalIgnoreCase) ||
            u.Email.Contains(search, StringComparison.OrdinalIgnoreCase));

        return Ok(filtered);
    }

    // GET: api/users/1
    [HttpGet("{id:int}")]
    public ActionResult<User> GetById(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return NotFound(new { error = $"User {id} not found." });
        }

        return Ok(user);
    }

    // POST: api/users
    [HttpPost]
    public ActionResult<User> Create([FromBody] User newUser)
    {
        var emailExists = Users.Any(u => u.Email.Equals(newUser.Email.Trim(), StringComparison.OrdinalIgnoreCase));
        if (emailExists)
        {
            return Conflict(new { error = "A user with this email already exists." });
        }

        newUser.Id = _nextId++;
        newUser.FirstName = newUser.FirstName.Trim();
        newUser.LastName = newUser.LastName.Trim();
        newUser.Email = newUser.Email.Trim();
        newUser.Role = newUser.Role.Trim();

        Users.Add(newUser);
        return CreatedAtAction(nameof(GetById), new { id = newUser.Id }, newUser);
    }

    // PUT: api/users/1
    [HttpPut("{id:int}")]
    public ActionResult<User> Update(int id, [FromBody] User updatedUser)
    {
        var existing = Users.FirstOrDefault(u => u.Id == id);
        if (existing is null)
        {
            return NotFound(new { error = $"User {id} not found." });
        }

        var emailInUse = Users.Any(u => u.Id != id && u.Email.Equals(updatedUser.Email.Trim(), StringComparison.OrdinalIgnoreCase));
        if (emailInUse)
        {
            return Conflict(new { error = "A user with this email already exists." });
        }

        existing.FirstName = updatedUser.FirstName.Trim();
        existing.LastName = updatedUser.LastName.Trim();
        existing.Email = updatedUser.Email.Trim();
        existing.Role = updatedUser.Role.Trim();
        existing.IsActive = updatedUser.IsActive;

        return Ok(existing);
    }

    // DELETE: api/users/1
    [HttpDelete("{id:int}")]
    public IActionResult Delete(int id)
    {
        var user = Users.FirstOrDefault(u => u.Id == id);
        if (user is null)
        {
            return NotFound(new { error = $"User {id} not found." });
        }

        Users.Remove(user);
        return NoContent();
    }
}
