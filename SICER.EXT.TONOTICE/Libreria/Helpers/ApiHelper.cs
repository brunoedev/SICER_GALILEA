using System;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;

namespace SICER.EXT.TONOTICE.Libreria.Helpers
{
    public class ApiHelper
    {
        public static HttpClient ApiClient { get; set; }

        public static void InitializeClient()
        {
            ApiClient = new HttpClient();
            ApiClient.DefaultRequestHeaders.Accept.Clear();
            ApiClient.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        }

        public static async Task<string> GetAsync(string url)
        {
            using (HttpResponseMessage response = await ApiClient.GetAsync(url))
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public static async Task<object> GetAsync(string url, Type type)
        {
            using (HttpResponseMessage response = await ApiClient.GetAsync(url))
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsAsync(type);
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public static string Get(string url)
        {
            using (HttpResponseMessage response = ApiClient.GetAsync(url).GetAwaiter().GetResult())
            {
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content;
                    return responseContent.ReadAsStringAsync().GetAwaiter().GetResult();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public static object Get(string url, Type type)
        {
            using (HttpResponseMessage response = ApiClient.GetAsync(url).GetAwaiter().GetResult())
            {
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content;
                    return responseContent.ReadAsAsync(type).GetAwaiter().GetResult();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public static async Task<string> PostAsync(string url, string json)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            using (HttpResponseMessage response = await ApiClient.PostAsync(url, data))
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public static string Post(string url, string json)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            using (HttpResponseMessage response = ApiClient.PostAsync(url, data).GetAwaiter().GetResult())
            {
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content;
                    return responseContent.ReadAsStringAsync().GetAwaiter().GetResult();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public string Post(string url, string json, HttpClient client)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            using (HttpResponseMessage response = client.PostAsync(url, data).GetAwaiter().GetResult())
            {
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content;
                    return responseContent.ReadAsStringAsync().GetAwaiter().GetResult();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }
        
        public async Task<string> PostAsync(string url, string json, HttpClient client)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            using (HttpResponseMessage response = await client.PostAsync(url, data))
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public async Task<string> DeleteAsync(string url, string json, HttpClient client)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri(url),
                Content = data
            };

            using (HttpResponseMessage response = await client.SendAsync(request))
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public string Delete(string url, string json, HttpClient client)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");

            var request = new HttpRequestMessage
            {
                Method = HttpMethod.Delete,
                RequestUri = new Uri(url),
                Content = data
            };

            using (HttpResponseMessage response = client.SendAsync(request).GetAwaiter().GetResult())
            {
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content;
                    return responseContent.ReadAsStringAsync().GetAwaiter().GetResult();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public static async Task<string> PutAsync(string url, string json)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            using (HttpResponseMessage response = await ApiClient.PutAsync(url, data))
            {
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }

        public string Put(string url, string json, HttpClient client)
        {
            var data = new StringContent(json, Encoding.UTF8, "application/json");
            using (HttpResponseMessage response = client.PutAsync(url, data).GetAwaiter().GetResult())
            {
                if (response.IsSuccessStatusCode)
                {
                    var responseContent = response.Content;
                    return responseContent.ReadAsStringAsync().GetAwaiter().GetResult();
                }
                else
                {
                    throw new System.Exception(response.ReasonPhrase);
                }
            }
        }
    }
}
