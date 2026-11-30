
using System.Security.Claims;
using Holistic_Hiking.Controllers;
using Holistic_Hiking.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for the CommentsController
[TestFixture]
public class CommentsControllerTests
{
    // -----------------------------------------
    // HELPER METHOD
    // -----------------------------------------

    // Creates the controller without connecting
    // to the actual database.
    private static CommentsController MakeController(
        bool loggedIn = false)
    {
        // These tests only check validation and
        // authentication before database access.
        var controller = new CommentsController(
            null!,
            null!
        );

        // Create a fake HTTP context.
        var httpContext = new DefaultHttpContext();

        // Simulate a logged-in user if requested.
        if (loggedIn)
        {
            httpContext.User = new ClaimsPrincipal(
                new ClaimsIdentity(
                [
                    new Claim(
                        ClaimTypes.NameIdentifier,
                        "test-user-1")
                ],
                "TestAuth"));
        }

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        return controller;
    }

    // -----------------------------------------
    // CREATE COMMENT TESTS
    // -----------------------------------------

    // TEST 1
    [Test]
    public async Task Create_NotLoggedIn_ReturnsUnauthorized()
    {
        // Arrange
        var controller = MakeController();

        var dto = new CreateCommentDto
        {
            TrailId = 1,
            Text = "Great hiking trail!"
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<UnauthorizedResult>());
    }

    // TEST 2
    [Test]
    public async Task Create_EmptyText_ReturnsBadRequest()
    {
        // Arrange
        var controller = MakeController(loggedIn: true);

        var dto = new CreateCommentDto
        {
            TrailId = 1,
            Text = ""
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<BadRequestObjectResult>());
    }

    // TEST 3
    [Test]
    public async Task Create_CommentOver2000Characters_ReturnsBadRequest()
    {
        // Arrange
        var controller = MakeController(loggedIn: true);

        var dto = new CreateCommentDto
        {
            TrailId = 1,
            Text = new string('A', 2001)
        };

        // Act
        var result = await controller.Create(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<BadRequestObjectResult>());
    }

    // -----------------------------------------
    // UPDATE COMMENT TESTS
    // -----------------------------------------

    // TEST 4
    [Test]
    public async Task Update_NotLoggedIn_ReturnsUnauthorized()
    {
        // Arrange
        var controller = MakeController();

        var dto = new UpdateCommentDto
        {
            CommentId = 1,
            Text = "Updated hiking comment"
        };

        // Act
        var result = await controller.Update(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<UnauthorizedResult>());
    }

    // TEST 5
    [Test]
    public async Task Update_EmptyText_ReturnsBadRequest()
    {
        // Arrange
        var controller = MakeController(loggedIn: true);

        var dto = new UpdateCommentDto
        {
            CommentId = 1,
            Text = ""
        };

        // Act
        var result = await controller.Update(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<BadRequestObjectResult>());
    }

    // TEST 6
    [Test]
    public async Task Update_CommentOver2000Characters_ReturnsBadRequest()
    {
        // Arrange
        var controller = MakeController(loggedIn: true);

        var dto = new UpdateCommentDto
        {
            CommentId = 1,
            Text = new string('A', 2001)
        };

        // Act
        var result = await controller.Update(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<BadRequestObjectResult>());
    }
}
