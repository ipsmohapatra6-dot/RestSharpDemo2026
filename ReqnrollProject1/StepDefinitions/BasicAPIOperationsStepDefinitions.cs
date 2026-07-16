using FluentAssertions;
using GraphQL.Language.AST;
using GraphQLProductApp.Controllers;
using GraphQLProductApp.Data;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Reqnroll.Assist.Dynamic;
using RestSharp;
using System.IO;
//using System.Text.Json;

namespace RestSharpSpecflow.StepDefinitions
{
    [Binding]
    public class BasicAPIOperationsStepDefinitions
    {
        private readonly ScenarioContext _scenarioContext;
        private RestClient _restClient;
        private RestResponse _response;
        private string _token;
        public BasicAPIOperationsStepDefinitions(ScenarioContext scenarioContext)
        {
            _scenarioContext = scenarioContext;
            _restClient = _scenarioContext.Get<RestClient>("RestClient");
            _token = GetToken();
        }

        [Given("I perform a Get operation of {string}")]
        public async Task GivenIPerformAGetOperationOf(string path, Table table)
        {
            dynamic data = table.CreateDynamicInstance();
            //int productId = data.ProductId;            
            var restRequest = new RestRequest(path);
            restRequest.AddUrlSegment("id", (string)data.ProductId.ToString());
            restRequest.AddHeader("Authorization", $"Bearer {_token}" );
            _response = await _restClient.ExecuteAsync(restRequest);           


        }

        [Then("I should get product name as {string}")]
        public void ThenIShouldGetProductNameAs(string value)
        {
            JsonConvert.DeserializeObject<Product>(_response.Content).Name.Should().Be(value);
        }
        [Given("I executed Get operation of {string}")]
        public async Task GivenIExecutedGetOperationOf(string path, DataTable Table)
        {
            //var cleanedTable = new DataTable();
            //foreach (var header in Table.Header)
            //    cleanedTable.Header.Add(header.Trim());
            //cleanedTable.AddRow(Table.Rows[0]);           

            dynamic data = Table.CreateDynamicInstance();
            //int productId = data.ProductId;            
            var restRequest = new RestRequest(path);
            restRequest.AddQueryParameter("id", (string)data.ProductId.ToString());
            restRequest.AddQueryParameter("name", (string)data.Name.ToString());
            restRequest.AddHeader("Authorization", $"Bearer {_token}");
            _response = await _restClient.ExecuteAsync(restRequest); ;
        }

        [Then("I should get product name as {string} im response")]
        public void ThenIShouldGetProductNameAsImResponse(string value)
        {
            JsonConvert.DeserializeObject<Product>(_response.Content).Name.Should().Be(value);
        }


        private string GetToken()
        {
            var authRequest = new RestRequest("api/Authenticate/Login");
            //Typed object being passed as body in request
            authRequest.AddJsonBody(new LoginModel
            {
                UserName = "im",
                Password = "12345690"
            });

            //Perform GET operation
            var authResponse = _restClient.PostAsync(authRequest).Result.Content;

            //Token from JSON object
            return JObject.Parse(authResponse)["token"].ToString();
        }
    }
}
