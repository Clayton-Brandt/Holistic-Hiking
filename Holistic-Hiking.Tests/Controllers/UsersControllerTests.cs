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
    // -----------------------------------------
    // CONTROLLER SETUP
    // -----------------------------------------

    // Create the controller with a fake repository.
    // Optionally simulate a logged-in user.
    private static UsersController MakeController(
        FakeUserRepository repository,
        string? loggedInId = null)
    {
        // Create a fake HTTP context.
        var httpContext = new DefaultHttpContext();

        // Simulate authentication when an ID is provided.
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

        // Create the real controller using our fake repository.
        return new UsersController(repository)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = httpContext
            }
        };
    }

    // -----------------------------------------
    // USER PROFILE TESTS
    // -----------------------------------------

    // TEST 17
    [Test]
    public async Task Profile_ExplicitExistingId_ReturnsMatchingUser()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        // Act
        var result = await controller.Profile("user-1");

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var view = (ViewResult)result;
        var user = (User)view.Model!;

        Assert.That(user.Id, Is.EqualTo("user-1"));
    }

    // TEST 18
    [Test]
    public async Task Profile_NoIdAndNoLogin_ReturnsChallenge()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        // Act
        var result = await controller.Profile(null);

        // Assert
        Assert.That(result, Is.InstanceOf<ChallengeResult>());
    }

    // TEST 19
    [Test]
    public async Task Profile_NoExplicitId_UsesLoggedInUserId()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(
            repository, "user-1");

        // Act
        var result = await controller.Profile(null);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
        Assert.That(
            repository.LastReadId,
            Is.EqualTo("user-1"));
    }

    // TEST 20
    [Test]
    public async Task Profile_UnknownUser_ReturnsNotFound()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        // Act
        var result = await controller.Profile("missing");

        // Assert
        Assert.That(result, Is.InstanceOf<NotFoundResult>());
    }

    // -----------------------------------------
    // EDIT PROFILE GET TESTS
    // -----------------------------------------

    // TEST 21
    [Test]
    public async Task EditGet_NoLogin_ReturnsChallenge()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        // Act
        var result = await controller.Edit();

        // Assert
        Assert.That(result, Is.InstanceOf<ChallengeResult>());
    }

    // TEST 22
    [Test]
    public async Task EditGet_LoggedInExistingUser_ReturnsProfileView()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(
            repository, "user-1");

        // Act
        var result = await controller.Edit();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var view = (ViewResult)result;
        var user = (User)view.Model!;

        Assert.That(
            user.FirstName,
            Is.EqualTo("Taylor"));
    }

    // -----------------------------------------
    // EDIT PROFILE POST TESTS
    // -----------------------------------------

    // TEST 23
    [Test]
    public async Task EditPost_NoLogin_ReturnsChallenge()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(repository);

        var user = new User
        {
            FirstName = "Taylor"
        };

        // Act
        var result = await controller.Edit(user);

        // Assert
        Assert.That(result, Is.InstanceOf<ChallengeResult>());
    }

    // TEST 24
    [Test]
    public async Task EditPost_BlankFirstName_RejectsUpdate()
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
            controller.ModelState.ContainsKey(
                nameof(User.FirstName)),
            Is.True);

        Assert.That(repository.UpdateCalls, Is.Zero);
    }

    // TEST 25
    [Test]
    public async Task EditPost_FirstNameOver50Characters_RejectsUpdate()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(
            repository, "user-1");

        var user = new User
        {
            FirstName = new string('A', 51)
        };

        // Act
        var result = await controller.Edit(user);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        Assert.That(
            controller.ModelState.ContainsKey(
                nameof(User.FirstName)),
            Is.True);

        Assert.That(repository.UpdateCalls, Is.Zero);
    }

    // TEST 26
    [Test]
    public async Task EditPost_LastNameOver50Characters_RejectsUpdate()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(
            repository, "user-1");

        var user = new User
        {
            FirstName = "Taylor",
            LastName = new string('B', 51)
        };

        // Act
        var result = await controller.Edit(user);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        Assert.That(
            controller.ModelState.ContainsKey(
                nameof(User.LastName)),
            Is.True);

        Assert.That(repository.UpdateCalls, Is.Zero);
    }

    // TEST 27
    [Test]
    public async Task EditPost_BiographyOver1000Characters_RejectsUpdate()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(
            repository, "user-1");

        var user = new User
        {
            FirstName = "Taylor",
            UserBio = new string('C', 1001)
        };

        // Act
        var result = await controller.Edit(user);

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        Assert.That(
            controller.ModelState.ContainsKey(
                nameof(User.UserBio)),
            Is.True);

        Assert.That(repository.UpdateCalls, Is.Zero);
    }

    // -----------------------------------------
    // DASHBOARD TEST
    // -----------------------------------------

    // TEST 28
    [Test]
    public async Task Dashboard_LoggedInExistingUser_ReturnsDashboardModel()
    {
        // Arrange
        var repository = new FakeUserRepository();
        var controller = MakeController(
            repository, "user-1");

        // Act
        var result = await controller.Dashboard();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());

        var view = (ViewResult)result;
        var user = (User)view.Model!;

        Assert.That(user.Id, Is.EqualTo("user-1"));

        Assert.That(
            repository.LastDashboardId,
            Is.EqualTo("user-1"));
    }

    // -----------------------------------------
    // FAKE USER REPOSITORY
    // -----------------------------------------

    // Simulates the user repository without Identity
    // database access or Entity Framework.
    private sealed class FakeUserRepository : IUserRepository
    {
        private readonly User _user = new()
        {
            Id = "user-1",
            FirstName = "Taylor"
        };

        // Record which ID the controller requested.
        public string? LastReadId { get; private set; }

        public string? LastDashboardId { get; private set; }

        // Count how many times an update is attempted.
        public int UpdateCalls { get; private set; }

        // Return a user if the requested ID exists.
        public Task<User?> ReadAsync(string id)
        {
            LastReadId = id;

            return Task.FromResult<User?>(
                id == _user.Id ? _user : null);
        }

        // Return all sample users.
        public Task<IEnumerable<User>> ReadAllAsync()
        {
            return Task.FromResult<IEnumerable<User>>(
                new[] { _user });
        }

        // Simulate updating a user's profile.
        public Task<User?> UpdateAsync(
            string id, User user)
        {
            UpdateCalls++;

            return Task.FromResult<User?>(
                id == _user.Id ? user : null);
        }

        // Return the user for the dashboard.
        public Task<User?> ReadDashboardAsync(string id)
        {
            LastDashboardId = id;

            return Task.FromResult<User?>(
                id == _user.Id ? _user : null);
        }
    }
}
