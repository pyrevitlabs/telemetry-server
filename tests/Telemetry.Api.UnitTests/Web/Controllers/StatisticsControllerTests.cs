using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Telemetry.Api.Application.DTOs;
using Telemetry.Api.Application.Interfaces;
using Telemetry.Api.Web.Controllers;

namespace Telemetry.Api.UnitTests.Web.Controllers;

public class StatisticsControllerTests
{
    [Test]
    public async Task Overview_UsesQueryServiceAndRequestCancellation()
    {
        using CancellationTokenSource cancellation = new();
        Mock<IStatisticsQueryService> service = new();
        StatisticsOverviewDto expected = new() {TotalCommandExecutions = 12, ActiveUsers = 3};
        service.Setup(item => item.GetOverviewAsync(It.IsAny<StatisticsQueryFilter>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        StatisticsController controller = new(service.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext {RequestAborted = cancellation.Token}
            }
        };

        StatisticsOverviewDto result = await controller.Overview(new StatisticsQueryFilter());

        await Assert.That(result).IsEqualTo(expected);
        service.Verify(item => item.GetOverviewAsync(It.IsAny<StatisticsQueryFilter>(), cancellation.Token), Times.Once);
    }
}

