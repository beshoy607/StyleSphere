using System.Net;
using System.Text.RegularExpressions;

namespace StyleSphere.Tests;

public record PageResult(HttpStatusCode Status, string Path, string Text);

// Uses the shop the way a browser does: it opens a page, takes the hidden
// anti-forgery token from its form, and submits it with the session cookie.
public sealed class Browser(HttpClient client)
{
    public string Email { get; set; } = "";

    public async Task<PageResult> OpenAsync(string path) => await ReadAsync(await client.GetAsync(path));

    // formPage is where the token comes from; action is where the form is sent.
    public async Task<PageResult> SubmitAsync(
        string formPage, Dictionary<string, string> fields, string? action = null)
    {
        var token = await TokenAsync(formPage);
        var content = new FormUrlEncodedContent(new Dictionary<string, string>(fields)
        {
            ["__RequestVerificationToken"] = token,
        });
        return await ReadAsync(await client.PostAsync(action ?? formPage, content));
    }

    public async Task<PageResult> SubmitFileAsync(
        string formPage, Dictionary<string, string> fields, string fileName, byte[] file)
    {
        using var content = new MultipartFormDataContent();
        content.Add(new StringContent(await TokenAsync(formPage)), "__RequestVerificationToken");
        foreach (var (name, value) in fields) content.Add(new StringContent(value), name);
        content.Add(new ByteArrayContent(file), "imageFile", fileName);
        return await ReadAsync(await client.PostAsync(formPage, content));
    }

    public Task<PageResult> AddToCartAsync(int productId, int quantity = 1) =>
        SubmitAsync("/Products", new()
        {
            ["productId"] = productId.ToString(), ["quantity"] = quantity.ToString(),
        }, "/AddToCart");

    public Task<PageResult> PlaceOrderAsync(string method = "Credit Card") =>
        SubmitAsync("/login", new() { ["paymentMethod"] = method }, "/PlaceOrder");

    private async Task<string> TokenAsync(string page)
    {
        var html = await (await client.GetAsync(page)).Content.ReadAsStringAsync();
        return Regex.Match(html, "name=\"__RequestVerificationToken\"[^>]*value=\"([^\"]+)\"").Groups[1].Value;
    }

    private static async Task<PageResult> ReadAsync(HttpResponseMessage response) => new(
        response.StatusCode,
        response.RequestMessage!.RequestUri!.PathAndQuery,
        WebUtility.HtmlDecode(await response.Content.ReadAsStringAsync()));
}
