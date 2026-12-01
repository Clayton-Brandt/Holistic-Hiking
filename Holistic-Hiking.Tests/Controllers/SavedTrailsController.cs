using Holistic_Hiking.Controllers;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for SavedTrailsController
[TestFixture]
public class SavedTrailsControllerTests
{
    /* ----------------------------------
               HELPER METHOD
    ------------------------------------- */

    // Create a controller with an unauthenticated
    // user and without accessing the database.
    private static SavedTrailsController MakeController()
    {
        var controller = new SavedTrailsController(null!);

        controller.ControllerContext = new ControllerContext
        {
            HttpContext = new DefaultHttpContext()
        };

        return controller;
    }

    /* ----------------------------------
               SAVE BOOKMARK
    ------------------------------------- */

    // Test No. 21 - Sad Case
    // Verify that unauthenticated users cannot
    // bookmark a trail.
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

    /* ----------------------------------
              REMOVE BOOKMARK
    ------------------------------------- */

    // Test No. 22 - Sad Case
    // Verify that unauthenticated users cannot
    // remove a bookmarked trail.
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
}
