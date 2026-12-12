using EU.Core.Common.Const;
using EU.Core.Common.Helper;
using EU.Core.Model;
using RestSharp;
using System.Net.Http.Headers;

namespace EU.Core.Common.Https;

public class RequestUtility
{
    // 复用连接，不自动跳转或保存 Cookie；不经过记录签名 URL 的日志处理器。
    private static readonly HttpClient RangeClient = new(new SocketsHttpHandler
    {
        AllowAutoRedirect = false,
        UseCookies = false,
        PooledConnectionLifetime = TimeSpan.FromMinutes(5)
    })
    { Timeout = TimeSpan.FromSeconds(30) };

    /// <summary>
    /// 获取指定字节范围的流式响应，不进行 JSON 反序列化。
    /// 调用方负责释放响应，并将整体超时令牌继续传入响应正文读取操作。
    /// </summary>
    public async Task<HttpResponseMessage> GetRangeAsync(Uri url, long from, long to, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(url);
        if (!url.IsAbsoluteUri || (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps))
            throw new ArgumentException("请求地址必须是完整的 HTTP/HTTPS URL。", nameof(url));
        ArgumentOutOfRangeException.ThrowIfNegative(from);
        if (to < from) throw new ArgumentOutOfRangeException(nameof(to));

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Range = new RangeHeaderValue(from, to);
        return await RangeClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
    }

    private RestSharp.Helper helper;

    public RequestUtility()
    {
        helper = new RestSharp.Helper();
    }
    public async Task<RestResponse> Get(string baseUrl)
    {
        //helper.AddCertificate("", "");
        var client = helper.SetUrl(baseUrl, "");
        var request = helper.CreateGetRequest();
        request.RequestFormat = DataFormat.Json;
        //request.Timeout
        var response = await helper.GetResponseAsync(client, request);
        return response;
    }
    public async Task<ServiceResult<T>> Get<T>(string baseUrl)
    {
        var response = await Get(baseUrl);
        if (response.IsSuccessful)
        {
            var content = response.Content;
            return ServiceResult<T>.OprateSuccess(JsonHelper.JsonToObj<T>(content), ResponseText.QUERY_SUCCESS);
        }
        else
            return ServiceResult<T>.OprateFailed(response.ErrorMessage);
    }
    public async Task<RestResponse> Post(string baseUrl, object postData)
    {
        //helper.AddCertificate("", "");
        var client = helper.SetUrl(baseUrl, "");
        var request = helper.CreateGetRequest();
        request.RequestFormat = DataFormat.Json;
        request.Method = Method.Post;
        request.AddHeader("Content-Type", "application/json");

        if (postData != null)
            request.AddJsonBody(postData);

        var response = await helper.GetResponseAsync(client, request);
        return response;
    }
    public async Task<ServiceResult<T>> Post<T>(string baseUrl, object postData)
    {
        var response = await Post(baseUrl, postData);
        if (response.IsSuccessful)
        {
            var content = response.Content;
            return ServiceResult<T>.OprateSuccess(JsonHelper.JsonToObj<T>(content), ResponseText.QUERY_SUCCESS);
        }
        else
            return ServiceResult<T>.OprateFailed(response.ErrorMessage);
    }
}
