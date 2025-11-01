using System.Net.Http;
using System.Threading.Tasks;

public class HtmlLoader
{
    public async Task<string> LoadAsync(string url)
    {
        using HttpClient client = new HttpClient();
        var response = await client.GetAsync(url);
        response.EnsureSuccessStatusCode();
        return await response.Content.ReadAsStringAsync();
    }//?
}
