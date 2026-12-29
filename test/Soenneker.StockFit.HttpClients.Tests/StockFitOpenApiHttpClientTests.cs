using System.Linq;
using System.Threading.Tasks;
using Soenneker.StockFit.HttpClients.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.StockFit.HttpClients.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class StockFitOpenApiHttpClientTests : HostedUnitTest
{
    private readonly IStockFitOpenApiHttpClient _httpclient;

    public StockFitOpenApiHttpClientTests(Host host) : base(host)
    {
        _httpclient = Resolve<IStockFitOpenApiHttpClient>(true);
    }

    [Test]
    public async Task ConfiguresAndCachesClient()
    {
        var client = await _httpclient.Get();
        await Assert.That(client.BaseAddress?.AbsoluteUri).IsEqualTo("https://api.stockfit.io/v1");
        await Assert.That(client.DefaultRequestHeaders.GetValues("Authorization").Single()).IsEqualTo("Bearer unit-test-key");
        await Assert.That(ReferenceEquals(client, await _httpclient.Get())).IsTrue();
    }
}
