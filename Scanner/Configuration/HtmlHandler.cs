namespace Scanner.Configuration;

using System.Net.Http;
using HtmlAgilityPack;
using Utils;

public class HtmlHandler : IHtmlHandler
{
	private const int RequestTimeoutSeconds = 30;

	private static readonly HttpClient HttpClient = CreateHttpClient();

	private static HttpClient CreateHttpClient()
	{
		var client = new HttpClient { Timeout = TimeSpan.FromSeconds(RequestTimeoutSeconds) };
		client.DefaultRequestHeaders.Add("User-Agent",
			"Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (HTML, like Gecko) Chrome/126.0.0.0 Safari/537.36 Edg/126.0.0.0");
		return client;
	}

	public Task<HtmlDocument> ScanHtml(string url)
	{
		return Retry.WithRetryAsync(async () =>
		{
			using var cts = new CancellationTokenSource(TimeSpan.FromSeconds(RequestTimeoutSeconds));
			HtmlDocument doc = new();
			string html = await HttpClient.GetStringAsync(url, cts.Token);
			doc.LoadHtml(html);
			return doc;
		}, $"Fetching HTML: {url}", TimeSpan.FromSeconds(10));
	}
}