using Holistic_Hiking.Controllers;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for HomeController
[TestFixture]
public class HomeControllerTests
{
    /* ----------------------------------
                  HOME PAGE
    ------------------------------------- */

    // Test No. 16 - Happy Case
    // Verify that the Index action returns a view.
    [Test]
    public void Index_ReturnsView()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.Index();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
    }

    /* ----------------------------------
                  ABOUT PAGE
    ------------------------------------- */

    // Test No. 17 - Happy Case
    // Verify that the About action returns a view.
    [Test]
    public void About_ReturnsView()
    {
        // Arrange
        var controller = new HomeController();

        // Act
        var result = controller.About();

        // Assert
        Assert.That(result, Is.InstanceOf<ViewResult>());
    }
}
