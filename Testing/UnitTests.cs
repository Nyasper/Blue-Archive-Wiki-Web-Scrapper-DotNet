namespace Testing;

using FluentAssertions;
using HtmlAgilityPack;
using Scanner.CharaList;
using Scanner.Configuration;
using Xunit;

public class UnitTests
{
	private class MockHtmlHandler(string html) : IHtmlHandler
	{
		public Task<HtmlDocument> ScanHtml(string url)
		{
			var doc = new HtmlDocument();
			doc.LoadHtml(html);
			return Task.FromResult(doc);
		}
	}

	[Fact]
	public async Task CharaListScanner_DecodesHtmlEntitiesAndNormalizesRedWinter()
	{
		const string sampleHtml = @"
		<table>
			<tbody>
				<tr><th>Header</th></tr>
				<tr data-school=""red&#95;winter"" data-releasedate-jp=""2026-09-23"">
					<td>
						<a title=""Anna"">
							<img src=""//static.wikitide.net/Anna.png"" />
						</a>
					</td>
				</tr>
				<tr data-school=""red winter"" data-releasedate-jp=""2026-09-23"">
					<td>
						<a title=""Erina"">
							<img src=""//static.wikitide.net/Erina.png"" />
						</a>
					</td>
				</tr>
				<tr data-school=""millennium"" data-releasedate-jp=""2021-02-04"">
					<td>
						<a title=""Yuuka"">
							<img src=""//static.wikitide.net/Yuuka.png"" />
						</a>
					</td>
				</tr>
			</tbody>
		</table>";

		var scanner = new CharaListScanner(new MockHtmlHandler(sampleHtml));
		var students = await scanner.ScanCharaList();

		students.Should().HaveCount(3);
		
		var anna = students.FirstOrDefault(s => s.CharaName == "Anna");
		anna.Should().NotBeNull();
		anna!.School.Should().Be("red_winter");

		var erina = students.FirstOrDefault(s => s.CharaName == "Erina");
		erina.Should().NotBeNull();
		erina!.School.Should().Be("red_winter");

		var yuuka = students.FirstOrDefault(s => s.CharaName == "Yuuka");
		yuuka.Should().NotBeNull();
		yuuka!.School.Should().Be("millennium");
	}

	[Theory]
	[InlineData("Eimi_(Swimsuit)", "swimsuit")]
	[InlineData("Cherino", "default")]
	[InlineData("Hoshino_(Battle)", "battle")]
	[InlineData("Shun_(Kid)", "default")]
	public async Task CharaListScanner_CalculatesSkinSetCorrectly(string charaName, string expectedSkinSet)
	{
		string sampleHtml = $@"
		<table>
			<tbody>
				<tr><th>Header</th></tr>
				<tr data-school=""millennium"" data-releasedate-jp=""2023-12-06"">
					<td>
						<a title=""{charaName}"">
							<img src=""//static.wikitide.net/thumb.png"" />
						</a>
					</td>
				</tr>
			</tbody>
		</table>";

		var scanner = new CharaListScanner(new MockHtmlHandler(sampleHtml));
		var students = await scanner.ScanCharaList();

		students.Should().HaveCount(1);
		students[0].SkinSet.Should().Be(expectedSkinSet);
	}
}
