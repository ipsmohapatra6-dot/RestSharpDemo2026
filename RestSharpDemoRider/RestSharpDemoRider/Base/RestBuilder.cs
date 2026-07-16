using RestSharp;
using System.Threading.Tasks;

namespace RestSharpDemoRider.Base
{
    public interface IRestBuilder
    {
        IRestBuilder WithBody(object body);
        Task<T?> WithDelete<T>();
        Task<T?> WithGet<T>();
        IRestBuilder WithHeader(string name, string value);
        Task<T?> WithPatch<T>();
        Task<T?> WithPost<T>();
        Task<T?> WithPut<T>();
        Task<RestResponse> WithPost();
        IRestBuilder WithQueyParameter(string name, string value);
        IRestBuilder WithRequest(string requestUrl);
        IRestBuilder WithUrlSegment(string name, string value);
        IRestBuilder WithFile(string fileName, string path, string contentType);
        Task<RestResponse> WithExecute();
    }
    public class RestBuilder: IRestBuilder
    {
        private readonly IRestLibrary _restLibrary;
        public RestBuilder(IRestLibrary restLibrary)
        {
            _restLibrary = restLibrary;
        }
        private RestRequest RestRequest { get; set; } = null!;
        public IRestBuilder WithRequest(string requestUrl)
        {
            RestRequest = new RestRequest(requestUrl);
            return this;
        }
        public IRestBuilder WithHeader(string name, string value)
        {
            RestRequest.AddHeader(name, value);
            return this;
        }
        public IRestBuilder WithUrlSegment(string name, string value)
        {
            RestRequest.AddUrlSegment(name, value);
            return this;
        }
        public IRestBuilder WithQueyParameter(string name, string value)
        {
            RestRequest.AddQueryParameter(name, value);
            return this;
        }
        public IRestBuilder WithBody(object body)
        {
            RestRequest.AddBody(body);
            return this;
        }
        public async Task<T?> WithGet<T>()
        {
            return await _restLibrary.RestClient.GetAsync<T>(RestRequest);
        }
        public async Task<T?> WithPost<T>()
        {
            return await _restLibrary.RestClient.PostAsync<T>(RestRequest);
        }
        public async Task<RestResponse> WithPost()
        {
            return await _restLibrary.RestClient.PostAsync(RestRequest);
        }
        public async Task<T?> WithPut<T>()
        {
            return await _restLibrary.RestClient.PutAsync<T>(RestRequest);
        }
        public async Task<T?> WithPatch<T>()
        {
            return await _restLibrary.RestClient.PatchAsync<T>(RestRequest);
        }
        public async Task<T?> WithDelete<T>()
        {
            return await _restLibrary.RestClient.DeleteAsync<T>(RestRequest);
        }
        public IRestBuilder WithFile(string fileName,string path,string contentType)
        {
            RestRequest.AddFile(fileName, path, contentType);
            return this;
        }
        public async Task<RestResponse> WithExecute()
        {
           return  await _restLibrary.RestClient.ExecuteAsync(RestRequest);
        }
    }
}
