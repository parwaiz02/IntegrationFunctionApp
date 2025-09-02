using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;
using Microsoft.Azure.Functions.Worker.Http;
using Microsoft.Extensions.Logging;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text;
using FunctionAppTest.Models;

namespace FunctionAppTest
{
    public class ContactFunction
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger _logger;

        public ContactFunction(IHttpClientFactory httpClientFactory, ILoggerFactory loggerFactory)
        {
            _httpClient = httpClientFactory.CreateClient();
            _logger = loggerFactory.CreateLogger<ContactFunction>();
        }

        [Function("ContactHttpTrigger")]
        public async Task<HttpResponseData> Run(
            [HttpTrigger(AuthorizationLevel.Function, "post")] HttpRequestData req)
        {
            _logger.LogInformation("ContactHttpTrigger invoked.");

            // Read incoming JSON
            var requestBody = await new StreamReader(req.Body).ReadToEndAsync();
            var contact = JsonSerializer.Deserialize<ContactDto>(requestBody);

            _logger.LogInformation($"Received contact: {contact?.FirstName} {contact?.LastName}");

            // Forward to dummy API
            var content = new StringContent(requestBody, Encoding.UTF8, "application/json");
            var response = await _httpClient.PostAsync("https://jsonplaceholder.typicode.com/posts", content);

            // Prepare response back to Power Automate
            var responseData = req.CreateResponse(response.IsSuccessStatusCode ? System.Net.HttpStatusCode.OK : System.Net.HttpStatusCode.BadRequest);
            await responseData.WriteStringAsync($"Forwarded contact {contact?.FirstName} to dummy API. Status: {response.StatusCode}");

            return responseData;
        }
    }
}
