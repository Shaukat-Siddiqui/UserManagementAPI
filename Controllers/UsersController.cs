using Microsoft.AspNetCore.Mvc;
using UserManagementAPI.Models;
using UserManagementAPI.Services;

namespace UserManagementAPI.Controllers;

/// <summary>
/// API controller for managing user records.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class UsersController : ControllerBase
{
    private readonly IUserService _userService;
    private readonly ILogger<UsersController> _logger;

    public UsersController(IUserService userService, ILogger<UsersController> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    /// <summary>
    /// Retrieves all users.
    /// </summary>
    /// <returns>A list of all users.</returns>
    /// <response code="200">Returns the list of users.</response>
    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<User>), StatusCodes.Status200OK)]
    public IActionResult GetAllUsers()
    {
        _logger.LogInformation("Retrieving all users");
        var users = _userService.GetAllUsers();
        return Ok(users);
    }

    /// <summary>
    /// Retrieves a specific user by their unique identifier.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <returns>The user if found.</returns>
    /// <response code="200">Returns the user.</response>
    /// <response code="404">If the user is not found.</response>
    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult GetUserById(Guid id)
    {
        _logger.LogInformation("Retrieving user with ID: {UserId}", id);
        
        var user = _userService.GetUserById(id);
        if (user == null)
        {
            _logger.LogWarning("User not found with ID: {UserId}", id);
            return NotFound(new { error = "Not Found", message = $"User with ID {id} was not found." });
        }

        return Ok(user);
    }

    /// <summary>
    /// Creates a new user.
    /// </summary>
    /// <param name="user">The user to create.</param>
    /// <returns>The created user.</returns>
    /// <response code="201">Returns the newly created user.</response>
    /// <response code="400">If the user data is invalid.</response>
    [HttpPost]
    [ProducesResponseType(typeof(User), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public IActionResult CreateUser([FromBody] User user)
    {
        if (user == null)
        {
            return BadRequest(new { error = "Bad Request", message = "User data is required." });
        }

        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            return BadRequest(new { error = "Bad Request", message = "First name is required." });
        }

        if (string.IsNullOrWhiteSpace(user.LastName))
        {
            return BadRequest(new { error = "Bad Request", message = "Last name is required." });
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            return BadRequest(new { error = "Bad Request", message = "Email is required." });
        }

        _logger.LogInformation("Creating new user: {FirstName} {LastName}", user.FirstName, user.LastName);
        
        var createdUser = _userService.CreateUser(user);
        
        return CreatedAtAction(
            nameof(GetUserById),
            new { id = createdUser.Id },
            createdUser);
    }

    /// <summary>
    /// Updates an existing user's details.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <param name="user">The updated user data.</param>
    /// <returns>The updated user.</returns>
    /// <response code="200">Returns the updated user.</response>
    /// <response code="400">If the user data is invalid.</response>
    /// <response code="404">If the user is not found.</response>
    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(User), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult UpdateUser(Guid id, [FromBody] User user)
    {
        if (user == null)
        {
            return BadRequest(new { error = "Bad Request", message = "User data is required." });
        }

        if (string.IsNullOrWhiteSpace(user.FirstName))
        {
            return BadRequest(new { error = "Bad Request", message = "First name is required." });
        }

        if (string.IsNullOrWhiteSpace(user.LastName))
        {
            return BadRequest(new { error = "Bad Request", message = "Last name is required." });
        }

        if (string.IsNullOrWhiteSpace(user.Email))
        {
            return BadRequest(new { error = "Bad Request", message = "Email is required." });
        }

        _logger.LogInformation("Updating user with ID: {UserId}", id);
        
        var updatedUser = _userService.UpdateUser(id, user);
        if (updatedUser == null)
        {
            _logger.LogWarning("User not found for update with ID: {UserId}", id);
            return NotFound(new { error = "Not Found", message = $"User with ID {id} was not found." });
        }

        return Ok(updatedUser);
    }

    /// <summary>
    /// Deletes a user by their unique identifier.
    /// </summary>
    /// <param name="id">The user's unique identifier.</param>
    /// <returns>No content on success.</returns>
    /// <response code="204">If the user was successfully deleted.</response>
    /// <response code="404">If the user is not found.</response>
    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult DeleteUser(Guid id)
    {
        _logger.LogInformation("Deleting user with ID: {UserId}", id);
        
        var deleted = _userService.DeleteUser(id);
        if (!deleted)
        {
            _logger.LogWarning("User not found for deletion with ID: {UserId}", id);
            return NotFound(new { error = "Not Found", message = $"User with ID {id} was not found." });
        }

        return NoContent();
    }
}