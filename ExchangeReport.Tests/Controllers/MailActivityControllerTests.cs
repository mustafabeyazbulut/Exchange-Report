using ExchangeReport.Controllers;
using ExchangeReport.Models;
using ExchangeReport.Models.ViewModels;
using ExchangeReport.Services;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace ExchangeReport.Tests.Controllers;

public class MailActivityControllerTests
{
    [Fact]
    public async Task Index_ReturnsViewWithEmailActivityViewModel()
    {
        var mockService = new Mock<IGraphReportService>();
        mockService
            .Setup(s => s.GetEmailActivityAsync(It.IsAny<ReportPeriod>()))
            .ReturnsAsync(new EmailActivityViewModel
            {
                Rows = new List<EmailActivityRow>
                {
                    new() { Date = "2024-01-01", Send = 50, Receive = 80, Read = 60 }
                }
            });

        var controller = new MailActivityController(mockService.Object);
        var result = await controller.Index("d7");

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<EmailActivityViewModel>(viewResult.Model);
        Assert.True(model.HasData);
        Assert.Single(model.Rows);
    }

    [Fact]
    public async Task Index_EmptyData_ReturnsViewWithNoRows()
    {
        var mockService = new Mock<IGraphReportService>();
        mockService
            .Setup(s => s.GetEmailActivityAsync(It.IsAny<ReportPeriod>()))
            .ReturnsAsync(new EmailActivityViewModel());

        var controller = new MailActivityController(mockService.Object);
        var result = await controller.Index(null);

        var viewResult = Assert.IsType<ViewResult>(result);
        var model = Assert.IsType<EmailActivityViewModel>(viewResult.Model);
        Assert.False(model.HasData);
    }
}
