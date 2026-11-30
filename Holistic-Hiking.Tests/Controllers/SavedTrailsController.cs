
using System.Security.Claims;
using Holistic_Hiking.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for the SavedTrailsController
[TestFixture]
public class SavedTrailsControllerTests
{
    // -----------------------------------------
    // HELPER METHOD
    // -----------------------------------------

    private static SavedTrailsController MakeController(
        bool authenticatedWithoutId = false)
    {
        // These tests return before database access.
        var controller = new SavedTrailsController(null!);

        // Create a fake HTTP context.
        var httpContext = new DefaultHttpContext();

        if (authenticatedWithoutId)
        {
            // Simulate an authenticated identity
            // that has no user ID claim.
            httpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                    Array.Empty<Claim>(),
                    "TestAuth"));
        }

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        return controller;
    }

    // -----------------------------------------
    // SAVE BOOKMARK TESTS
    // -----------------------------------------

    // TEST 7
    [Test]
    public async Task Save_NotLoggedIn_ReturnsChallenge()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Save(1);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<ChallengeResult>());
    }

    // TEST 8
    [Test]
    public async Task Save_AuthenticatedWithoutUserId_ReturnsChallenge()
    {
        // Arrange
        var controller = MakeController(
            authenticatedWithoutId: true);

        // Act
        var result = await controller.Save(1);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<ChallengeResult>());
    }

    // -----------------------------------------
    // REMOVE BOOKMARK TESTS
    // -----------------------------------------

    // TEST 9
    [Test]
    public async Task Remove_NotLoggedIn_ReturnsChallenge()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Remove(1);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<ChallengeResult>());
    }

    // TEST 10
    [Test]
    public async Task Remove_AuthenticatedWithoutUserId_ReturnsChallenge()
    {
        // Arrange
        var controller = MakeController(
            authenticatedWithoutId: true);

        // Act
        var result = await controller.Remove(1);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<ChallengeResult>());
    }
}
