using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.Extensions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

namespace EmailSenderAzureFunctionApp;

public class Function1
{
    private readonly ILogger<Function1> _logger;

    readonly private HttpClient _httpClient=new HttpClient();
    public Function1(ILogger<Function1> logger)
    {
        _logger = logger;
        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", AppConstants.ApiKey);
    }

    [Function("SendEmail")]
    public  async Task<IActionResult> Run([HttpTrigger(AuthorizationLevel.Anonymous, "get", "post")] HttpRequestData req)
    {

        var email = System.Web.HttpUtility.ParseQueryString(req.Url.Query)["email"];
        try { _ = new System.Net.Mail.MailAddress(email); }
        catch { return new BadRequestObjectResult("Invalid email format."); }
        _logger.LogInformation(email);
        var payload = new
        {
            from = "onboarding@resend.dev",
            to = email ,
            subject = "Test email",
            html = "<p>Hello from Azure Functions ✌️😎✅</p>"
        };

        var content = new StringContent(
             JsonSerializer.Serialize(payload),
             Encoding.UTF8,
            "application/json");

        await _httpClient.PostAsync("https://api.resend.com/emails", content);

        return new OkObjectResult("Email Sent 🔫🔫!");
    }
}