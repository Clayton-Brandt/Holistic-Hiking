using System.Security.Claims;
using Holistic_Hiking.Controllers;
using Holistic_Hiking.Models.Entities;
using Holistic_Hiking.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for UsersController
[TestFixture]
public class UsersControllerTests
{
    /* ----------------------------------
               HELPER METHOD
    ------------------------------------- */

    // Create a controller with a fake user repository
    // and optionally simulate a logged-in user.
    private static UsersController MakeController(
        FakeUserRepository repository,
        string? loggedInId = null)
    {
        var httpContext = new DefaultHttpContext();

        // Simulate a logged-in user.
        if (loggedInId is not null)
        {
            httpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                [
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        loggedInId)
                ],
                "TestAuth"));
        }

        return new UsersController(repository)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };
    }

    /* ----------------------------------
                USER PROFILE
    ------------------------------------- */

    // Test No. 10 - Happy Case
    // Verify that the current user's profile is returned.
    [Test]
    public async Task Profile_LoggedInUser_ReturnsProfile()
    {
        // Arrange
        var repository = new FakeUserRepository();

        var controller = MakeController(
            repository, "user-1");

        // Act
        var result = await controller.Profile(null);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var user = (User)((ViewResult)result).Model!;

        Assert.That(user.Id, Is.EqualTo("user-1"));
    }

    // Test No. 11 - Sad Case
    // Verify that a nonexistent user returns NotFound.
    [Test]
    public async Task Profile_NonexistentUser_ReturnsNotFound()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        // Act
        var result = await controller.Profile("missing");

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    // Test No. 12 - Sad Case
    // Verify that a visitor without a user ID
    // cannot access their own profile.
    [Test]
    public async Task Profile_NotLoggedIn_ReturnsChallenge()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        // Act
        var result = await controller.Profile(null);

        // Assert
        Assert.That(result, Is.InstanceOf<ChallengeResult>());
    }

    /* ----------------------------------
              PROFILE VALIDATION
    ------------------------------------- */

    // Test No. 13 - Sad Case
    // Verify that a blank first name is rejected.
    [Test]
    public async Task Edit_BlankFirstName_RejectsUpdate()
    {
        // Arrange
        var repository = new FakeUserRepository();

        var controller = MakeController(
            repository, "user-1");

        var user = new User
        {
            FirstName = "   "
        };

        // Act
        var result = await controller.Edit(user);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        Assert.That(
            controller.ModelState.IsValid,
            Is.False);

        Assert.That(
            controller.ModelState.ContainsKey(
                nameof(User.FirstName)),
            Is.True);

        Assert.That(repository.UpdateCalls, Is.Zero);
    }

    // Test No. 14 - Sad Case
    // Verify that a biography exceeding 1000
    // characters is rejected.
    [Test]
    public async Task Edit_BiographyTooLong_RejectsUpdate()
    {
        // Arrange
        var repository = new FakeUserRepository();

        var controller = MakeController(
            repository, "user-1");

        var user = new User
        {
            FirstName = "Taylor",
            UserBio = new string('A', 1001)
        };

        // Act
        var result = await controller.Edit(user);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        Assert.That(
            controller.ModelState.IsValid,
            Is.False);

        Assert.That(
            controller.ModelState.ContainsKey(
                nameof(User.UserBio)),
            Is.True);

        Assert.That(repository.UpdateCalls, Is.Zero);
    }

    /* ----------------------------------
                USER DASHBOARD
    ------------------------------------- */

    // Test No. 15 - Happy Case
    // Verify that the dashboard returns the correct user.
    [Test]
    public async Task Dashboard_LoggedInUser_ReturnsView()
    {
        // Arrange
        var repository = new FakeUserRepository();

        var controller = MakeController(
            repository, "user-1");

        // Act
        var result = await controller.Dashboard();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var user = (User)((ViewResult)result).Model!;

        Assert.That(user.Id, Is.EqualTo("user-1"));

        Assert.That(
            repository.LastDashboardId,
            Is.EqualTo("user-1"));
    }

    /* ----------------------------------
              FAKE REPOSITORY
    ------------------------------------- */

    // Simulates user repository operations
    // without accessing the Identity database.
    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly User _user = new()
        {
            Id = "user-1",
            FirstName = "Taylor"
        };

        // Record the requested dashboard user ID.
        public string? LastDashboardId { get; private set; }

        // Count attempted profile updates.
        public int UpdateCalls { get; private set; }

        // Return a user by ID.
        public Task<User?> ReadAsync(string id)
        {
            return Task.FromResult<User?>(
                id == _user.Id ? _user : null);
        }

        // Return all sample users.
        public Task<IEnumerable<User>> ReadAllAsync()
        {
            return Task.FromResult<IEnumerable<User>>(
                new[] { _user });
        }

        // Simulate updating a user profile.
        public Task<User?> UpdateAsync(string id, User user)
        {
            UpdateCalls++;

            return Task.FromResult<User?>(
                id == _user.Id ? user : null);
        }

        // Return the user's dashboard information.
        public Task<User?> ReadDashboardAsync(string id)
        {
            LastDashboardId = id;

            return Task.FromResult<User?>(
                id == _user.Id ? _user : null);
        }
    }
}
