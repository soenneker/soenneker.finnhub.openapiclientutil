using Soenneker.Finnhub.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.Finnhub.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class FinnhubOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IFinnhubOpenApiClientUtil _openapiclientutil;

    public FinnhubOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IFinnhubOpenApiClientUtil>(true);
    }

    [Test]
    public void Default()
    {

    }
}
