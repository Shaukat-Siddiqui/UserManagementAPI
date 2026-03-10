using UserManagementAPI.Models;

namespace UserManagementAPI.Services;

/// <summary>
/// Interface for user management operations.
/// </summary>
public interface IUserService
{
    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A list of all users.</returns>
    IEnumerable<User> GetAllUsers();
    
    /// <summary>
    /// Retrieves a user by their unique identifier.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <returns>The user if found, otherwise null.</returns>
    User? GetUserById(Guid id);
    
    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="user">The user to create.</param>
    /// <returns>The created user with assigned ID.</returns>
    User CreateUser(User user);
    
    /// <summary>
    /// Updates an existing user.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <param name="user">The updated user data.</param>
    /// <returns>The updated user if found, otherwise null.</returns>
    User? UpdateUser(Guid id, User user);
    
    /// <summary>
    /// Deletes a user by their unique identifier.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <returns>True if the user was deleted, false if not found.</returns>
    bool DeleteUser(Guid id);
}