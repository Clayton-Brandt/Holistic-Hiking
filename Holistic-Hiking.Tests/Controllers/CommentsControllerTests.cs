using System.Security.Claims;
using Holistic_Hiking.Controllers;
using Holistic_Hiking.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for CommentsController
[TestFixture]
public class CommentsControllerTests
{
    /* ----------------------------------
               HELPER METHOD
    ------------------------------------- */

    // Create a controller without accessing the database.
    private static CommentsController MakeController(
        bool loggedIn = false)
    {
        // These tests return before database access.
        var controller = new CommentsController(
            null!, null!);

        var httpContext = new DefaultHttpContext();

        // Simulate a logged-in user.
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

    /* ----------------------------------
               CREATE COMMENT
    ------------------------------------- */

    // Test No. 18 - Sad Case
    // Verify that unauthenticated users cannot
    // create comments.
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

    // Test No. 19 - Sad Case
    // Verify that empty comments are rejected.
    [Test]
    public async Task Create_EmptyComment_ReturnsBadRequest()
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

    /* ----------------------------------
               UPDATE COMMENT
    ------------------------------------- */

    // Test No. 20 - Sad Case
    // Verify that an updated comment cannot
    // exceed 2000 characters.
    [Test]
    public async Task Update_CommentTooLong_ReturnsBadRequest()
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
