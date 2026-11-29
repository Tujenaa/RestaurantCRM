using System.Net.Http.Headers;

namespace RestaurantCRM.Web.Services;

/// <summary>
/// Gắn JWT của khách đang đăng nhập (lưu trong Session "Token" lúc đăng nhập) vào mọi request gọi API.
/// API lấy mã khách hàng từ token, nên khách chỉ đặt / xem / hủy được đơn của chính mình.
/// </summary>
public sealed class ApiTokenHandler : DelegatingHandler
{
    private readonly IHttpContextAccessor _httpContextAccessor;

    public ApiTokenHandler(IHttpContextAccessor httpContextAccessor)
    {
        _httpContextAccessor = httpContextAccessor;
    }

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        var token = _httpContextAccessor.HttpContext?.Session.GetString("Token");
        if (!string.IsNullOrWhiteSpace(token) && request.Headers.Authorization == null)
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        }
        return base.SendAsync(request, cancellationToken);
    }
}
