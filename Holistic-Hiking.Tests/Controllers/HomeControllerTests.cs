using Holistic_Hiking.Controllers;
using Microsoft.AspNetCore.Mvc;
using NUnit.Framework;

namespace Holistic_Hiking.Tests.Controllers;

// Unit tests for HomeController
[TestFixture]
public class HomeControllerTests
{
    // -----------------------------------------
    // TEST 29 - HOME PAGE
    // -----------------------------------------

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

    // -----------------------------------------
    // TEST 30 - ABOUT PAGE
    // -----------------------------------------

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
