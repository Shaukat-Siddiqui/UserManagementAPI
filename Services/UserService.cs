using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// In-memory implementation of user management service.
/// </summary>
public class UserService : IUserService
{
    private readonly List<User> _users = new();
    private readonly object _lock = new();

    public UserService()
    {
        // Initialize with some sample data
        _users = new List<User>
        {
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000001"),
                FirstName = "John",
                LastName = "Doe",
                Email = "john.doe@techhive.com",
                Department = "IT",
                CreatedAt = DateTime.UtcNow.AddDays(-30)
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000002"),
                FirstName = "Jane",
                LastName = "Smith",
                Email = "jane.smith@techhive.com",
                Department = "HR",
                CreatedAt = DateTime.UtcNow.AddDays(-15)
            },
            new User
            {
                Id = Guid.Parse("00000000-0000-0000-0000-000000000003"),
                FirstName = "Bob",
                LastName = "Johnson",
                Email = "bob.johnson@techhive.com",
                Department = "Finance",
                CreatedAt = DateTime.UtcNow.AddDays(-7)
            }
        };
    }

    /// <inheritdoc/>
    public IEnumerable<User> GetAllUsers()
    {
        lock (_lock)
        {
            return _users.ToList();
        }
    }

    /// <inheritdoc/>
    public User? GetUserById(Guid id)
    {
        lock (_lock)
        {
            return _users.FirstOrDefault(u => u.Id == id);
        }
    }

    /// <inheritdoc/>
    public User CreateUser(User user)
    {
        lock (_lock)
        {
            user.Id = Guid.NewGuid();
            user.CreatedAt = DateTime.UtcNow;
            user.UpdatedAt = null;
            _users.Add(user);
            return user;
        }
    }

    /// <inheritdoc/>
    public User? UpdateUser(Guid id, User user)
    {
        lock (_lock)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == id);
            if (existingUser == null)
            {
                return null;
            }

            existingUser.FirstName = user.FirstName;
            existingUser.LastName = user.LastName;
            existingUser.Email = user.Email;
            existingUser.Department = user.Department;
            existingUser.UpdatedAt = DateTime.UtcNow;
            
            return existingUser;
        }
    }

    /// <inheritdoc/>
    public bool DeleteUser(Guid id)
    {
        lock (_lock)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user == null)
            {
                return false;
            }

            _users.Remove(user);
            return true;
        }
    }
}