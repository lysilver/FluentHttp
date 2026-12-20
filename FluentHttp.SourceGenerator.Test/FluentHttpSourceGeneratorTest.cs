using FluentHttp.Abstractions;
using Xunit;

namespace FluentHttp.SourceGenerator.Test
{
    public class FluentHttpSourceGeneratorTest
    {
        private ITestOutputHelper testOutput { get; }

        public FluentHttpSourceGeneratorTest(ITestOutputHelper testOutputHelper)
        {
            testOutput = testOutputHelper;
        }

        [Fact]
        public void TestFluentHttpGenerator()
        {
            string source = """
                using FluentHttp.Abstractions;
                using System.Collections.Generic;
                using System.IO;
                using System.Net.Http;
                using System.Threading;
                using System.Threading.Tasks;

                namespace FluentHttp.Test;

                [FluentHttp(AppId = "order", Url = "api/v1/order", Name = "OrderConsumer", ClientName = "OrderClient")]
                public interface IOrderConsumer
                {
                    /// <summary>
                    /// 获取所有订单
                    /// </summary>
                    /// <returns></returns>
                    [HttpGet(AppId = "order", Url = "all")]
                    Task<IEnumerable<Order>> GetOrders();

                    [HttpGet(AppId = "order", Url = "all")]
                    ValueTask<IEnumerable<Order>> GetOrdersAsync();

                    [HttpGet(Url = "/api/v1/order/all")]
                    Task<IEnumerable<Order>> GetAllOrders();

                    [HttpGet(AppId = "order", Url = "all")]
                    Task<IEnumerable<Order>> GetOrdersWithToken(CancellationToken cancellationToken = default);

                    [HttpGet(AppId = "order", Url = "all", HttpReturnType = HttpReturnType.String)]
                    Task<string> GetOrdersStringWithToken(CancellationToken cancellationToken = default);

                    [HttpGet(AppId = "order", Url = "all", HttpReturnType = HttpReturnType.Stream)]
                    Task<Stream> GetOrderStream();

                    [HttpPut(AppId = "order", Url = "/api/v1/order/{id}", HttpReturnType = HttpReturnType.Stream)]
                    Task<Stream> UpdateOrderStream([PathVariable] int id, Order order, CancellationToken cancellationToken = default);

                    [HttpDelete(AppId = "order", Url = "/api/v1/order/{id}", HttpReturnType = HttpReturnType.Stream)]
                    Task<Stream> DeleteOrderStream([PathVariable] int id);

                    [HttpFileUpload(AppId = "order", Url = "/api/v1/order/single-file", HttpReturnType = HttpReturnType.Stream)]
                    Task<Stream> UploadFileStream([FilePathVariable] string filepath);

                    /// <summary>
                    /// 根据id获取订单
                    /// </summary>
                    /// <param name="id"></param>
                    /// <returns></returns>
                    [HttpGet(AppId = "order", Url = "/api/v1/order/{id}")]
                    Task<Order> GetOrderById([PathVariable] int id);

                    [HttpGet(AppId = "order", Url = "/api/v1/order/{id}")]
                    Task<Order> GetOrderByIdWithCode([PathVariable] int id, int code);

                    [HttpGet(AppId = "order", Url = "/api/v1/order/{id}", HttpReturnType = HttpReturnType.String)]
                    Task<string> GetOrderByIdToString([PathVariable] int id);

                    /// <summary>
                    /// 创建订单
                    /// </summary>
                    /// <param name="order"></param>
                    /// <returns></returns>
                    [HttpPost(AppId = "order", Url = "/api/v1/order")]
                    Task<Order> CreateOrder(Order order);

                    [HttpPost(AppId = "order", Url = "/api/v1/order", HttpReturnType = HttpReturnType.Stream)]
                    Task<Stream> CreateOrderStream(Order order);

                    [HttpResponseMessage(AppId = "order", Url = "/api/v1/order", HttpMethod = HttpMethodType.Post)]
                    Task<HttpResponseMessage> CreateOrder_2(Order order);

                    [HttpPut(AppId = "order", Url = "/api/v1/order/{id}")]
                    Task<Order> UpdateOrder([PathVariable] int id, Order order);

                    [HttpPatch(AppId = "order", Url = "/api/v1/order/{id}")]
                    Task<Order> UpdatePatchOrder([PathVariable] int id, Order order);

                    [HttpPatch(AppId = "order", Url = "/api/v1/order/{id}", UseJsonPatch = false)]
                    Task<Order> UpdatePatchOrderJson([PathVariable] int id, Order order);

                    [HttpDelete(AppId = "order", Url = "/api/v1/order/{id}")]
                    Task<Order> DeleteOrder([PathVariable] int id);

                    [HttpFileUpload(AppId = "order", Url = "/api/v1/order/single-file")]
                    Task<Order> UploadFileByPath([FilePathVariable] string filepath);

                    [HttpFileUpload(AppId = "order", Url = "/api/v1/order/multi-file")]
                    Task<Order> UploadMultipartFileByPath([FilePathVariable] List<string> filepath);
                }
                """;
            var harness = new SourceGeneratorTestHarness(source)
                .AddGenerator<HttpIncrementalGenerator>()
                .AddReferenceType(typeof(FluentHttpAttribute));
            var result = harness.Run();
            var code = string.Join(Environment.NewLine, result.GeneratedTrees.Select(static t => t.GetText().ToString()));

            Assert.Contains("public partial class OrderConsumer : FluentHttp.Test.IOrderConsumer", code);
            Assert.Contains("var client = _clientFactory.CreateClient(\"OrderClient\");", code);
            Assert.Contains("client.HttpGet<IEnumerable<Order>>(_clientAdapter, \"order\", \"api/v1/order/all\")", code);
            Assert.Contains("public async ValueTask<IEnumerable<Order>> GetOrdersAsync()", code);
            Assert.Contains("using var res = await client.HttpResponseMessageAsync<object>(_clientAdapter, \"order\", $\"api/v1/order/{id}\", HttpMethod.Get, null);", code);
            Assert.Contains("return await res.Content.ReadAsStringAsync();", code);
            Assert.Contains("client.HttpGet<Order>(_clientAdapter, \"order\", $\"api/v1/order/{id}\")", code);
            Assert.Contains("client.HttpGet<Order>(_clientAdapter, \"order\", $\"api/v1/order/{id}?code={code}\")", code);
            Assert.DoesNotContain("var query = string.Join", code);
            Assert.Contains("client.HttpPost<Order, Order>(_clientAdapter, \"order\", \"api/v1/order\", order)", code);
            Assert.Contains("client.HttpPatch<Order, Order>(_clientAdapter, \"order\", $\"api/v1/order/{id}\", order, contentType: HttpContentType.Json)", code);
            Assert.Contains("client.HttpResponseMessageAsync<Order>(_clientAdapter, \"order\", \"api/v1/order\", HttpMethod.Post, order)", code);
            Assert.Contains("client.HttpDelete<Order>(_clientAdapter, \"order\", $\"api/v1/order/{id}\")", code);
            Assert.Contains("client.UploadFile<Order>(_clientAdapter, \"order\", \"api/v1/order/single-file\", filepath)", code);
            Assert.Contains("Task<Stream> GetOrderStream()", code);
            Assert.Contains("client.HttpGetStream(_clientAdapter, \"order\", \"api/v1/order/all\")", code);
            Assert.Contains("Task<Stream> CreateOrderStream(Order order)", code);
            Assert.Contains("client.HttpPostStream<Order>(_clientAdapter, \"order\", \"api/v1/order\", order)", code);
            Assert.Contains("Task<IEnumerable<Order>> GetOrdersWithToken(CancellationToken cancellationToken = default)", code);
            Assert.Contains("client.HttpGet<IEnumerable<Order>>(_clientAdapter, \"order\", \"api/v1/order/all\", cancellationToken: cancellationToken)", code);
            Assert.Contains("using var res = await client.HttpResponseMessageAsync<object>(_clientAdapter, \"order\", \"api/v1/order/all\", HttpMethod.Get, null, cancellationToken: cancellationToken);", code);
            Assert.Contains("return await res.Content.ReadAsStringAsync(cancellationToken);", code);
            Assert.Contains("client.HttpSendStream<Order>(_clientAdapter, \"order\", $\"api/v1/order/{id}\", HttpMethod.Put, order, cancellationToken: cancellationToken)", code);
            Assert.Contains("client.HttpSendStream<object>(_clientAdapter, \"order\", $\"api/v1/order/{id}\", HttpMethod.Delete, null)", code);
            Assert.Contains("Task.FromException<Stream>(new NotSupportedException(\"HttpReturnType.Stream is not supported for HttpFileUpload.\"))", code);
            Assert.Contains("services.TryAdd(ServiceDescriptor.Describe(typeof(FluentHttp.Test.IOrderConsumer), typeof(FluentHttp.Test.OrderConsumer), lifetime))", code);
            Assert.Contains("namespace TestAssembly", code);
        }

        [Fact]
        public void TestHttpHeadGenerator()
        {
            string source = """
                using FluentHttp.Abstractions;
                using System.Net.Http;
                using System.Threading.Tasks;

                namespace FluentHttp.Test;

                [FluentHttp(AppId = "order", Url = "api/v1/order")]
                public interface IOrderConsumer
                {
                    [HttpHead(AppId = "order", Url = "/api/v1/order/head/{id}")]
                    Task<HttpResponseMessage> HeadOrder([PathVariable] int id);

                    [HttpHead(AppId = "order", Url = "/api/v1/order/head/{id}")]
                    Task<Order> HeadOrderById([PathVariable] int id);
                }
                """;
            var harness = new SourceGeneratorTestHarness(source)
                .AddGenerator<HttpIncrementalGenerator>()
                .AddReferenceType(typeof(FluentHttpAttribute));
            var result = harness.Run();
            var code = string.Join(Environment.NewLine, result.GeneratedTrees.Select(static t => t.GetText().ToString()));

            // HttpResponseMessage 返回类型：走 HttpResponseMessageAsync + HttpMethod.Head
            Assert.Contains("client.HttpResponseMessageAsync<object>(_clientAdapter, \"order\", $\"api/v1/order/head/{id}\", HttpMethod.Head, null)", code);
            // 非 HttpResponseMessage 返回类型：HEAD 无响应体，生成明确的 NotSupportedException，不再生成 HttpHead<T>
            Assert.Contains("Task.FromException<Order>(new NotSupportedException(\"HttpHead is only supported when returning HttpResponseMessage.\"))", code);
            Assert.DoesNotContain("HttpHead<", code);
        }

        [Fact]
        public void TestHttpHeadFullyQualifiedAndAliasReturn()
        {
            string source = """
                using FluentHttp.Abstractions;
                using System.IO;
                using System.Net.Http;
                using System.Threading.Tasks;
                using HttpResp = System.Net.Http.HttpResponseMessage;

                namespace FluentHttp.Test;

                [FluentHttp(AppId = "order", Url = "api/v1/order")]
                public interface IOrderConsumer
                {
                    [HttpHead(AppId = "order", Url = "/api/v1/order/head/{id}")]
                    Task<System.Net.Http.HttpResponseMessage> HeadFullyQualified([PathVariable] int id);

                    [HttpHead(AppId = "order", Url = "/api/v1/order/head/{id}")]
                    Task<HttpResp> HeadAliased([PathVariable] int id);

                    [HttpHead(AppId = "order", Url = "/api/v1/order/head/{id}")]
                    Task HeadVoid([PathVariable] int id);

                    [HttpGet(AppId = "order", Url = "all", HttpReturnType = HttpReturnType.String)]
                    Task GetStringVoid();

                    [HttpGet(AppId = "order", Url = "all", HttpReturnType = HttpReturnType.Stream)]
                    Task GetStreamVoid();
                }
                """;
            var harness = new SourceGeneratorTestHarness(source)
                .AddGenerator<HttpIncrementalGenerator>()
                .AddReferenceType(typeof(FluentHttpAttribute));
            var result = harness.Run();
            var code = string.Join(Environment.NewLine, result.GeneratedTrees.Select(static t => t.GetText().ToString()));

            // 完全限定名与别名都应识别为 HttpResponseMessage，走正常的 HEAD 请求而不是 NotSupportedException
            Assert.Contains("client.HttpResponseMessageAsync<object>(_clientAdapter, \"order\", $\"api/v1/order/head/{id}\", HttpMethod.Head, null)", code);
            Assert.Equal(2, code.Split("HttpMethod.Head, null").Length - 1);
            Assert.Contains("throw new NotSupportedException(\"HttpHead is only supported when returning HttpResponseMessage.\");", code);
            // 非泛型 Task + String/Stream：不能生成 return string/Stream，改为明确抛错
            Assert.Contains("throw new NotSupportedException(\"HttpReturnType.String requires a generic Task<T>/ValueTask<T> return type.\");", code);
            Assert.Contains("throw new NotSupportedException(\"HttpReturnType.Stream requires a generic Task<T>/ValueTask<T> return type.\");", code);
            Assert.DoesNotContain("return await res.Content.ReadAsStringAsync(", code);
            Assert.DoesNotContain("client.HttpGetStream(", code);
        }

        [Fact]
        public void TestSignatureModifiersAndMissingAttribute()
        {
            string source = """
                using FluentHttp.Abstractions;
                using System.Collections.Generic;
                using System.Threading.Tasks;

                namespace FluentHttp.Test;

                [FluentHttp(AppId = "order", Url = "api/v1/order")]
                public interface IOrderConsumer
                {
                    [HttpGet(AppId = "order", Url = "/api/v1/order/search")]
                    Task<Order> Search(ref int id, params string[] tags);

                    [HttpGet(AppId = "order", Url = "/api/v1/order/echo")]
                    Task<T> Echo<T>(T value);

                    Task<Order> WithoutAttribute();
                }
                """;
            var harness = new SourceGeneratorTestHarness(source)
                .AddGenerator<HttpIncrementalGenerator>()
                .AddReferenceType(typeof(FluentHttpAttribute));
            var result = harness.Run();
            var code = string.Join(Environment.NewLine, result.GeneratedTrees.Select(static t => t.GetText().ToString()));

            // 签名修饰符（ref/params）与泛型方法参数应原样保留在实现签名上
            Assert.Contains("Task<Order> Search(ref int id, params string[] tags)", code);
            Assert.Contains("Task<T> Echo<T>(T value)", code);
            Assert.DoesNotContain("WithoutAttribute", code);
            // 无 HTTP 特性的方法应报告 FH001 诊断，而不是静默跳过
            Assert.Contains(result.Diagnostics, d => d.Id == "FH001");
        }
    }
}
