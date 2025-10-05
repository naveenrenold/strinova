using HtmlAgilityPack;
using Strinova.Endpoints;
using Strinova.Startup;

// var htmlDoc = await GetData();
// var weapons = htmlDoc?.GetElementbyId("Primary_weapons").ParentNode.ParentNode.NextSibling.SelectNodes("""td//a""");
// foreach (var weapon in weapons)
// {
//     Console.WriteLine(weapon.OuterHtml);
// }
// Console.WriteLine(weapons.OuterHtml);
var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<AppSettings>(builder.Configuration.GetSection("AppSettings"));
builder.AddDependencies();
builder.AddCors(builder.Configuration.GetSection("AppSettings:AllowedUrls").Get<string[]>() ?? []);
builder.AddSqlConnection(builder.Configuration.GetConnectionString("Database") ?? "");

//builder.AddAuthenticationDI();
//builder.AddAuthourizationDI();

var app = builder.Build();

app.UseCors("CorsPolicy");
app.UseHttpsRedirection();
//app.UseAuthentication();
//app.UseAuthorization();
app.UseSwagger();
app.UseSwaggerUI();


app.AddFormEndpoints();

app.Run();

static async Task<HtmlDocument?> GetData(string url = """https://strinova.org/wiki/Main_Page""", string outputFilePath = """./output.html""")
{
    var htmlWeb = new HtmlWeb();
    var htmlDoc = htmlWeb.Load(url);
    using (var streamWriter = new StreamWriter(outputFilePath))
    {
        await streamWriter.WriteAsync(htmlDoc.Text);
    }
    return htmlDoc;
}