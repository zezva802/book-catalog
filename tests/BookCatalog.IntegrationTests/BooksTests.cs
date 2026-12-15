using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace BookCatalog.IntegrationTests;

public class BooksTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task GetBooks_EmptyDatabase_ReturnsOkWithZeroTotal()
    {
        var response = await _client.GetAsync("/api/books");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var json = await response.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(0, json.GetProperty("totalCount").GetInt32());
    }
}