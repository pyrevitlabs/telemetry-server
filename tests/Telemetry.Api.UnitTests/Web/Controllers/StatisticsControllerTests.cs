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

    [Test]
    public async Task Extensions_UsesPagingQuery()
    {
        using CancellationTokenSource cancellation = new();
        Mock<IStatisticsQueryService> service = new();
        PagedResultDto<ExtensionRankingDto> expected = new()
        {
            Items = [new ExtensionRankingDto {ExtensionId = "bim-tools", ExecutionCount = 10}],
            TotalCount = 1,
            Page = 1,
            PageSize = 20
        };
        service.Setup(item => item.GetExtensionsAsync(
                It.IsAny<StatisticsQueryFilter>(),
                It.IsAny<StatisticsPagingQuery>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(expected);
        StatisticsController controller = Create(service, cancellation.Token);

        PagedResultDto<ExtensionRankingDto> result =
            await controller.Extensions(new StatisticsQueryFilter(), new StatisticsPagingQuery());

        await Assert.That(result).IsEqualTo(expected);
        service.Verify(item => item.GetExtensionsAsync(
            It.IsAny<StatisticsQueryFilter>(),
            It.IsAny<StatisticsPagingQuery>(),
            cancellation.Token), Times.Once);
    }

    [Test]
    public async Task ExtensionDetail_ReturnsNotFoundWhenMissing()
    {
        Mock<IStatisticsQueryService> service = new();
        service.Setup(item => item.GetExtensionDetailAsync(
                "missing",
                It.IsAny<StatisticsQueryFilter>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync((ExtensionDetailDto?) null);
        StatisticsController controller = Create(service, CancellationToken.None);

        ActionResult<ExtensionDetailDto> result =
            await controller.ExtensionDetail("missing", new StatisticsQueryFilter());

        await Assert.That(result.Result).IsTypeOf<NotFoundResult>();
    }

    private static StatisticsController Create(Mock<IStatisticsQueryService> service, CancellationToken token)
    {
        return new StatisticsController(service.Object)
        {
            ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext {RequestAborted = token}
            }
        };
    }
}

