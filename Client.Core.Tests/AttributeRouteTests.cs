using System.Net;
using System.Text;
using PayrollEngine.Client.Service;
using PayrollEngine.Client.Service.Api;

namespace PayrollEngine.Client.Core.Tests;

public sealed class AttributeRouteTests
{
    [Fact]
    public async Task Tenant_attribute_operations_use_the_named_attribute_route()
    {
        var handler = new RecordingHandler();
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://payroll.test/"),
        };
        using var payrollHttpClient = new PayrollHttpClient(httpClient);
        var service = new TenantService(payrollHttpClient);
        var context = new RootServiceContext();

        await service.GetAttributeAsync(context, 42, "example.attribute");
        await service.SetAttributeAsync(context, 42, "example.attribute", "\"value\"");
        await service.DeleteAttributeAsync(context, 42, "example.attribute");

        Assert.Equal(
        [
            new RequestRecord(HttpMethod.Get, "/api/tenants/42/attributes/example.attribute", null, null),
            new RequestRecord(
                HttpMethod.Post, "/api/tenants/42/attributes/example.attribute",
                "application/json", "\"\\\"value\\\"\""),
            new RequestRecord(HttpMethod.Delete, "/api/tenants/42/attributes/example.attribute", null, null),
        ], handler.Requests);
    }

    [Fact]
    public async Task Regulation_share_attribute_operations_use_the_named_share_route()
    {
        var handler = new RecordingHandler();
        using var httpClient = new HttpClient(handler)
        {
            BaseAddress = new Uri("https://payroll.test/"),
        };
        using var payrollHttpClient = new PayrollHttpClient(httpClient);
        var service = new RegulationShareService(payrollHttpClient);
        var context = new RootServiceContext();

        await service.GetAttributeAsync(context, 42, "example.attribute");
        await service.SetAttributeAsync(context, 42, "example.attribute", "\"value\"");
        await service.DeleteAttributeAsync(context, 42, "example.attribute");

        Assert.Equal(
        [
            new RequestRecord(
                HttpMethod.Get, "/api/shares/regulations/42/attributes/example.attribute", null, null),
            new RequestRecord(HttpMethod.Post, "/api/shares/regulations/42/attributes/example.attribute",
                "application/json", "\"\\\"value\\\"\""),
            new RequestRecord(
                HttpMethod.Delete, "/api/shares/regulations/42/attributes/example.attribute", null, null),
        ], handler.Requests);
    }

    private sealed record RequestRecord(HttpMethod Method, string Path, string? MediaType, string? Body);

    private sealed class RecordingHandler : HttpMessageHandler
    {
        public List<RequestRecord> Requests { get; } = [];

        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var body = request.Content is null ? null :
                await request.Content.ReadAsStringAsync(cancellationToken);
            Requests.Add(new RequestRecord(request.Method, request.RequestUri!.AbsolutePath,
                request.Content?.Headers.ContentType?.MediaType, body));
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("\"value\"", Encoding.UTF8, "application/json"),
            };
        }
    }
}
