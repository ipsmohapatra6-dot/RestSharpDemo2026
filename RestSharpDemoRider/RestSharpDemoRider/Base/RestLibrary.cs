using Microsoft.AspNetCore.Mvc.Testing;
using RestSharp;
using System;

namespace RestSharpDemoRider.Base
{
    public interface IRestLibrary
    {
        RestClient RestClient { get; }
    }

    public class RestLibrary : IRestLibrary
    {
        public RestLibrary()
        {
            var restClientOptions = new RestClientOptions
            {
                BaseUrl = new Uri("https://localhost:5001/"),
                RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true
            };
            RestClient = new RestClient(restClientOptions);
        }
        public RestClient RestClient { get; }
    }
}
    //***
    //The RestLibary enables test to run in memory by using the WebApplicationFactory class.
    //***

//public class RestLibrary : IRestLibrary
//{
//    public RestLibrary(WebApplicationFactory<GraphQLProductApp.Startup> webApplicationFactory)
//    {
//        var restClientOptions = new RestClientOptions
//        {
//            BaseUrl = new Uri("https://localhost:5001/"),
//            RemoteCertificateValidationCallback = (sender, certificate, chain, errors) => true
//        };
//        var client = webApplicationFactory.CreateDefaultClient();
//        RestClient = new RestClient(client,restClientOptions);
//    }
//    public RestClient RestClient { get; }
//}
//}
