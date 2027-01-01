using al_utils_app.Models;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace al_utils_app
{
    internal class Request
    {
        private const string URL = "https://graphql.anilist.co";
        private static readonly HttpClient client = new HttpClient();
        public static readonly Dictionary<string, object> EMPTY_VARS = new Dictionary<string, object>();

        public static Dictionary<string, object> BuildVariables(
            int? id=null,
            string? userName=null, 
            int? userId=null, 
            string? search=null,
            int? mediaId=null,
            double? score=null,
            int? progress=null,
            string? status=null)
        {
            Dictionary<string, object> variables = new Dictionary<string, object>();
            if (id != null)
                variables.Add("id", id);
            if (userName != null)
                variables.Add("userName", userName);
            if (userId != null)
                variables.Add("userId", userId);
            if (search != null)
                variables.Add("search", search);
            if (mediaId != null)
                variables.Add("mediaId", mediaId);
            if (score != null)
                variables.Add("score", score);
            if (progress != null)
                variables.Add("progress", progress);
            if (status != null)
                variables.Add("status", status);
            return variables;
        }

        public static async Task<Response?> RequestDataAsync(string query, Dictionary<string, object> variables, string? testToken=null, bool needAuth=false)
        {
            Dictionary<string, object> json = new Dictionary<string, object>();

            var contentType = new MediaTypeWithQualityHeaderValue("application/json");
            client.DefaultRequestHeaders.Accept.Add(contentType);

            if (needAuth)
                if (testToken != null)
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", testToken);
                else
                    client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Authentication.GetAccessToken());

            json.Add("query", query);
            json.Add("variables", JsonSerializer.Serialize(variables));
            string jsonString = JsonSerializer.Serialize(json);

            // request
            HttpResponseMessage response;
            if (needAuth)
                // https://stackoverflow.com/a/56944433/19656554
                response = client.PostAsync(URL, new StringContent(jsonString, Encoding.UTF8, "application/json")).GetAwaiter().GetResult();
            else
                response = await client.PostAsync(URL, new StringContent(jsonString, Encoding.UTF8, "application/json"));

            Debug.WriteLine(response.Content.ReadAsStringAsync().Result);

            if (!response.IsSuccessStatusCode)
                return null;

            jsonString = await response.Content.ReadAsStringAsync();

            Response? data = JsonSerializer.Deserialize<Response>(jsonString);
            return data;
        }
    }
}
