using GraphQLProductApp;
using GraphQLProductApp.Controllers;
using GraphQLProductApp.Data;
using Microsoft.AspNetCore.Mvc.Testing;
using Newtonsoft.Json.Linq;
using RestSharp;
using System.Text.Json;
using Xunit.Abstractions;

namespace RestSharpIntegrationTest
{
    public class UnitTest1
    {
        private readonly ITestOutputHelper _testOutputHelper;
        public UnitTest1(ITestOutputHelper testOutputHelper)
        {
            _testOutputHelper= testOutputHelper;
        }
        [Fact]
        public async Task Test1()
        {
            var application = new WebApplicationFactory<Program>();
            var client = application.CreateDefaultClient();
            var data=new
            {
                UserName = "im",
                Password= "1234590"
            };
            var json=JsonSerializer.Serialize(data);
            var content=new StringContent(json,System.Text.Encoding.UTF8,"application/json");
            var authResponse = await client.PostAsync("/api/Authenticate/Login", content);
            string _token=JObject.Parse(await authResponse.Content.ReadAsStringAsync())["token"].ToString();
            client.DefaultRequestHeaders.Authorization = new System.Net.Http.Headers.AuthenticationHeaderValue("Bearer", _token);

            var response = await client.GetAsync("/Product/GetProductById/2");
            response.EnsureSuccessStatusCode();
            _testOutputHelper.WriteLine(await response.Content.ReadAsStringAsync());
        }
        [Fact]
        public async Task GetProductTest()
        {
            var application = new WebApplicationFactory<Program>();
            var client = application.CreateDefaultClient();
            var restClient = new RestClient(client);
            var authRequest = new RestRequest("api/Authenticate/Login");
            authRequest.AddJsonBody(new LoginModel
            {
                UserName = "KK",
                Password = "123456"
            });

            var authResponse =  restClient.PostAsync(authRequest).Result.Content;
            string _token = JObject.Parse(authResponse)["token"].ToString();
            restClient.AddDefaultHeader("Authorization", "Bearer " + _token); 

            var response = await restClient.GetAsync<Product>(new RestRequest("/Product/GetProductById/2"));
            
            _testOutputHelper.WriteLine(response.Name);
            _testOutputHelper.WriteLine(response.Price.ToString());
        }
    }
}