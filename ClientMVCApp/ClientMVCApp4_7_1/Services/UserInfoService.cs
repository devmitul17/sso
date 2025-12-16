using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading.Tasks;
using ClientMVCApp4_7_1.Models;
using Newtonsoft.Json;

public class UserInfoService
{
    private readonly HttpClient _httpClient;

    public UserInfoService()
    {
        _httpClient = new HttpClient();
    }

    public async Task<UserInfo> GetUserInfoAsync(string accessToken)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "https://localhost:7002/connect/userinfo");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

        var response = await _httpClient.SendAsync(request);

        if (!response.IsSuccessStatusCode)
        {
            throw new HttpRequestException($"Failed to fetch user info: {response.StatusCode}");
        }

        var json = await response.Content.ReadAsStringAsync();
        var userInfo = JsonConvert.DeserializeObject<UserInfo>(json);

        return userInfo;
    }
}
