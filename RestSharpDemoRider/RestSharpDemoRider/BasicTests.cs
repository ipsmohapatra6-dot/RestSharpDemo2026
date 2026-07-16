using FluentAssertions;
using GraphQLProductApp.Controllers;
using GraphQLProductApp.Data;
using Newtonsoft.Json.Linq;
using RestSharp;
using RestSharpDemoRider.Base;
using System.Net;
using System.Threading.Tasks;
using Xunit;

namespace RestSharpDemoRider;

public class BasicTests
{
    //private readonly RestClient _client;

    //public BasicTests(RestLibrary restLibrary)
    //{
    //    restLibrary=new RestLibrary();
    //    _client = restLibrary.RestClient;
    //}
    //
    //private readonly RestClient _client;

    // Constructor receives the interface; DI should provide the registered RestLibrary singleton.
    //public BasicTests(IRestLibrary restLibrary)
    //{
    //    _client = restLibrary.RestClient;
    //}
    private readonly IRestFactory _restFactory;
    private string _token;
    public BasicTests(IRestFactory restFactory)
    {
        _restFactory = restFactory;
        _token = GetToken();
    }


    [Fact]
    public async Task GetOperationTest3()
    {
        var response = await _restFactory.Create()
            .WithRequest("Product/GetProductById/1")
            .WithHeader("Authorization", $"Bearer {_token}")
            .WithGet<Product>();
        //Rest Request
        //var request = new RestRequest("Product/GetProductById/1");
        //request.AddHeader("Authorization", $"Bearer {GetToken()}");
        ////Perform GET operation
        //var response = await _client.GetAsync<Product>(request);
        //Assert
        //response?.Name.Should().Be("Keyboard");
    }

    [Fact]
    public async Task GetWithQuerySegmentTest()
    {
        var response = await _restFactory.Create()
            .WithRequest("Product/GetProductById/{id}")
            .WithHeader("Authorization", $"Bearer {_token}")
            .WithUrlSegment("id", "2")
            .WithGet<Product>();
        //    //Rest Request
        //    var request = new RestRequest("Product/GetProductById/{id}");
        //    request.AddHeader("Authorization", $"Bearer {GetToken()}");
        //    request.AddUrlSegment("id", 2);
        //    //Perform GET operation
        //    var response = await _client.GetAsync<Product>(request);
        //    //Assert
        response?.Price.Should().Be(400);
    }

    [Fact]
    public async Task GetWithQueryParameterTest()
    {
        var response = await _restFactory.Create()
            .WithRequest("Product/GetProductByIdAndName")
            .WithHeader("Authorization", $"Bearer {_token}")
            .WithQueyParameter("id", "2")
            .WithQueyParameter("name", "Monitor")
            .WithGet<Product>();
        //    //Rest Request
        //    var request = new RestRequest("Product/GetProductByIdAndName");
        //    request.AddHeader("Authorization", $"Bearer {GetToken()}");
        //    request.AddQueryParameter("id", 2);
        //    request.AddQueryParameter("name", "Monitor");
        //    //Perform GET operation
        //    var response = await _client.GetAsync<Product>(request);
        //    //Assert
        response?.Price.Should().Be(400);
    }


    [Fact]
    public async Task PostProductTest()
    {
        var response = await _restFactory.Create()
            .WithRequest("Product/Create")
            .WithHeader("Authorization", $"Bearer {_token}")
            .WithBody(new Product
            {
                Name = "Cabinet",
                Description = "Gaming Cabinet",
                Price = 300,
                ProductType = ProductType.PERIPHARALS
            })
            .WithPost<Product>();
        //    //Rest Request
        //    var request = new RestRequest("Product/Create");
        //    request.AddHeader("Authorization", $"Bearer {GetToken()}");
        //    request.AddJsonBody(new Product
        //    {
        //        Name = "Cabinet",
        //        Description = "Gaming Cabinet",
        //        Price = 300,
        //        ProductType = ProductType.PERIPHARALS
        //    });
        //    //Perform POST operation
        //    var response = await _client.PostAsync<Product>(request);
        //    //Assert
        response?.Price.Should().Be(300);
    }


    [Fact]
    public async Task FileUploadTest()
    {
        var response = await _restFactory.Create()
            .WithRequest("Product")
            .WithHeader("Authorization", $"Bearer {_token}")           
            .WithFile("myFile", @"C:\Users\naren\OneDrive\Pictures\restsharp.png", "multipart/form-data")
            .WithPost();

        //    //Rest Request
        //    var request = new RestRequest("Product", Method.Post);
        //    request.AddHeader("Authorization", $"Bearer {GetToken()}");
        //    request.AddFile("myFile", @"C:\Users\naren\OneDrive\Pictures\restsharp.png", "multipart/form-data");
        //    //Perform Execute operation
        //var response = await _client.ExecuteAsync(request);
        //    //Assert
        response.StatusCode.Should().Be(HttpStatusCode.Created);
    }


    private string GetToken()
    {
        //Rest Request
        var authResponse = _restFactory.Create().
            WithRequest("api/Authenticate/Login").
            WithBody(new LoginModel
            {
                UserName = "KK",
                Password = "123456"
            })
            .WithPost()
            .Result
            .Content;
        // var authRequest = new RestRequest("api/Authenticate/Login");
        ////Typed object being passed as body in request
        // authRequest.AddJsonBody(new LoginModel
        // {
        //     UserName = "KK",
        //     Password = "123456"
        // });

        // //Perform GET operation
        // var authResponse = _client.PostAsync(authRequest).Result.Content;

        // //Token from JSON object
        return JObject.Parse(authResponse)["token"].ToString();
    }
}