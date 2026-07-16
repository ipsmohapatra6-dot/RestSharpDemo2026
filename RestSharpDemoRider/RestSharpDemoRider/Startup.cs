using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using RestSharpDemoRider.Base;

namespace RestSharpDemoRider;

public class Startup
{
    // Xunit.DependencyInjection (or similar test DI bootstrapper) looks for this to wire services.
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddSingleton<IRestLibrary, RestLibrary>()//one instaance is created once and shared accross all requests and entire application lifetime
            .AddScoped<IRestFactory, RestFactory>()//one instance is created per HTTP request and reused through out that request
            .AddScoped<IRestBuilder, RestBuilder>();//one instance is created per HTTP request and reused through out that request
    }
    //***
    //Service registration for running the tests in memory using WebApplicationFactory<Startup> class.
    //***
    //public void ConfigureServices(IServiceCollection services)
    //{
    //    services.AddSingleton<IRestLibrary>(new RestLibrary(new WebApplicationFactory<GraphQLProductApp.Startup>()))//one instaance is created once and shared accross all requests and entire application lifetime
    //        .AddScoped<IRestFactory, RestFactory>()//one instance is created per HTTP request and reused through out that request
    //        .AddScoped<IRestBuilder, RestBuilder>();//one instance is created per HTTP request and reused through out that request
    //}

}