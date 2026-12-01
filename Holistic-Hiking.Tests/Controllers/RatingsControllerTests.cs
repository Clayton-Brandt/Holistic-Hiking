using System.Security.Claims;
using Holistic_Hiking.Controllers;
using Holistic_Hiking.Models.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for RatingsController
[TestFixture]
public class RatingsControllerTests
{
    /* ----------------------------------
               HELPER METHOD
    ------------------------------------- */

    // Create a controller without accessing the database.
    private static RatingsController MakeController(
        bool loggedIn = false)
    {
        // These tests return before database access.
        var controller = new RatingsController(null!);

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
                RATE TRAIL
    ------------------------------------- */

    // Test No. 23 - Sad Case
    // Verify that unauthenticated users cannot
    // submit a trail rating.
    [Test]
    public async Task Rate_NotLoggedIn_ReturnsUnauthorized()
    {
        // Arrange
        var controller = MakeController();

        var dto = new RateTrailDto
        {
            TrailId = 1,
            Value = 5
        };

        // Act
        var result = await controller.Rate(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<UnauthorizedResult>());
    }

    // Test No. 24 - Sad Case
    // Verify that a rating below the minimum
    // allowed value is rejected.
    [Test]
    public async Task Rate_BelowMinimum_ReturnsBadRequest()
    {
        // Arrange
        var controller = MakeController(loggedIn: true);

        var dto = new RateTrailDto
        {
            TrailId = 1,
            Value = 0
        };

        // Act
        var result = await controller.Rate(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<BadRequestObjectResult>());
    }

    // Test No. 25 - Sad Case
    // Verify that a rating above the maximum
    // allowed value is rejected.
    [Test]
    public async Task Rate_AboveMaximum_ReturnsBadRequest()
    {
        // Arrange
        var controller = MakeController(loggedIn: true);

        var dto = new RateTrailDto
        {
            TrailId = 1,
            Value = 6
        };

        // Act
        var result = await controller.Rate(dto);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<BadRequestObjectResult>());
    }

    /* ----------------------------------
               DELETE RATING
    ------------------------------------- */

    // Test No. 26 - Sad Case
    // Verify that unauthenticated users cannot
    // delete a trail rating.
    [Test]
    public async Task Delete_NotLoggedIn_ReturnsUnauthorized()
    {
        // Arrange
        var controller = MakeController();

        // Act
        var result = await controller.Delete(1);

        // Assert
        Assert.That(
            result,
            Is.InstanceOf<UnauthorizedResult>());
    }
}
