using System.Net;
using Microsoft.Extensions.Options;
using WebApp.Models;

namespace WebApp.Services;

public class VnPaymnetService
{
    VnPayment payment;
    IHttpContextAccessor accessor;
    public VnPaymnetService(IOptions<VnPayment> options, IHttpContextAccessor accessor)
    {
        payment = options.Value;
        this.accessor = accessor;
    }

    public string ToUrl(Invoice obj)
    {
        SortedDictionary<string, string> dict = new SortedDictionary<string, string>
        {
            {"vnp_Amount", (obj.Amount *100000).ToString()},
            {"vnp_Command", payment.Command},
            {"vnp_CreateDate", obj.InvoiceDate.ToString("yyyyMMddHHmmss")},
            {"vnp_CurrCode", payment.CurrCode},
            //{"vnp_IpAddr", "127.0.0.1"},
            {"vnp_IpAddr", accessor.HttpContext!.Connection.RemoteIpAddress!.ToString()},
            {"vnp_Locale", payment.Locale},
            {"vnp_OrderInfo", $"Payment for {obj.Id} with amount {obj.Amount.ToString()}"},
            {"vnp_OrderType", payment.OrderType},
            {"vnp_ReturnUrl", payment.ReturnUrl},
            {"vnp_TmnCode", payment.TmnCode},
            {"vnp_TxnRef", obj.Id.ToString().Replace("-", "")},
            {"vnp_Version", payment.Version},

        };
        string query = string.Join("&", dict.Select(p => $"{p.Key}={WebUtility.UrlEncode(p.Value)}"));
        string secureHash = Helper.HmacSha512(query, payment.HashSecret);
        return $"{payment.BaseUrl}?{query}&vnp_SecureHash={secureHash}";


    }
}