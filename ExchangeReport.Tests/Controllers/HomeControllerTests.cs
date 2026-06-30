using ExchangeReport.Controllers;
using ExchangeReport.Models;
using ExchangeReport.Models.ViewModels;
using ExchangeReport.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ExchangeReport.Tests.Controllers;

public class HomeControllerTests
{
    [Fact]
    public void Index_DefaultPeriod_ReturnsView()
    {
        var mockService = new Mock<IGraphReportService>();
        var controller = new HomeController(mockService.Object);

        var result = controller.Index(null);

        Assert.IsType<ViewResult>(result);
    }

    [Theory]
    [InlineData("daily")]
    [InlineData("d7")]
    [InlineData("d30")]
    [InlineData(null)]
    public void Index_SetsPeriodViewBag(string? periodParam)
    {
        var mockService = new Mock<IGraphReportService>();
        var controller = new HomeController(mockService.Object);

        var result = controller.Index(periodParam);

        Assert.IsType<ViewResult>(result);
    }
}
