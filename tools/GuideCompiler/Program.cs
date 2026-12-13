using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using Markdig;
using MaterialSettings.Catalog;
using MaterialSettings.Core;

if (args.Length != 2 || !Regex.IsMatch(args[0], @"\A(?:[a-f0-9]{40}(?:-modified)?|unversioned)\z"))
    throw new InvalidOperationException("Expected source revision and source date.");
string revision=args[0];
string publishedRevision=revision.Split('-')[0];
var updated = DateTimeOffset.TryParse(args[1], out var instant) ? LocalTime.Format(instant) : "Date unavailable";
string version=typeof(SettingsCatalog).Assembly.GetName().Version!.ToString(3);
const string repo="https://github.com/Ding-Ding-Projects/MaterialSettings";
var docs = Path.GetFullPath("docs");
var files=Directory.GetFiles(docs,"*.md",SearchOption.AllDirectories).Order(StringComparer.Ordinal).ToArray();
if(files.Length==0 || !File.Exists(Path.Combine(docs,"wiki","pending","Home.md")))
    throw new InvalidDataException("Documentation or wiki content missing.");
string Relative(string file) => Path.GetRelativePath(docs,file).Replace('\\','/');
string Key(string file) => Relative(file)[..^3].Replace('/','-').ToLowerInvariant();
var pipeline = new MarkdownPipelineBuilder().UsePipeTables().DisableHtml().Build();
var articles = files.Select(file =>
{
    var source=File.ReadAllText(file);
    string title=source.Split('\n').First(l=>l.StartsWith("# "))[2..].Trim();
    string category=Relative(file).Split('/')[0];
    // The reader has a strict external-stylesheet policy. Table column layout
    // comes from the theme rather than per-cell Markdown-generated attributes.
    var html=Regex.Replace(Markdown.ToHtml(source,pipeline),
        " style=\"text-align: (?:left|right|center);\"", "");
    if (html.Contains(" style=",StringComparison.OrdinalIgnoreCase)) throw new InvalidDataException("Unexpected inline style.");
    html=Regex.Replace(html,"href=\"([^\"]+)\"",m =>
    {
        string link=System.Net.WebUtility.HtmlDecode(m.Groups[1].Value);
        if(link.StartsWith("https://",StringComparison.OrdinalIgnoreCase)) return m.Value;
        string path=link.Split('#')[0];
        string target=Path.GetFullPath(Path.Combine(Path.GetDirectoryName(file)!,path));
        if(!files.Contains(target,StringComparer.OrdinalIgnoreCase)) throw new InvalidDataException("Unknown article reference from "+Relative(file)+": "+link);
        return "href=\"#article/"+Key(target)+"\"";
    });
    if(Regex.IsMatch(html,@"<(script|iframe|embed|object|form|img)\b", RegexOptions.IgnoreCase))
        throw new InvalidDataException("An article contains unsupported embedded content.");
    return new { id=Key(file), title, category, html, source=repo+"/blob/"+publishedRevision+"/docs/"+Relative(file) };
}).ToArray();
if (articles.Select(a=>a.id).Distinct().Count()!=files.Length) throw new InvalidDataException("Duplicate document id.");

var pages=SettingsCatalog.Pages.Select(page=>
{
    var g=SettingGuides.All[page.Id];
    return new {page.Id,page.CategoryId,page.Title,page.Cantonese,page.Summary,page.SummaryCantonese,page.Keywords,
        page.Glyph,page.ParentId,route=page.Route??page.Id,g.Task,g.TaskCantonese,g.Steps,g.StepsCantonese,g.Caveat,g.CaveatCantonese,
        nativeCount=DeviceControls.ForPage(page.Id).Count(),workflow=SettingWorkflows.For(page.Id).ToString()};
}).ToArray();
if (pages.Length != 220 || SettingGuides.All.Count!=pages.Length || SettingsCatalog.Categories.Count!=11)
    throw new InvalidDataException("Reconcile the reviewed settings inventory before publication.");

var images = new List<object>();
const string gallery="evidence/gallery.json";
if (File.Exists(gallery))
{
    var inventory=JsonSerializer.Deserialize<Figure[]>(File.ReadAllBytes(gallery))!;
    foreach(var figure in inventory)
    {
        if(!Regex.IsMatch(figure.Id,@"\A[a-z0-9-]+\z")||figure.Alt.Length<8) throw new InvalidDataException("Invalid screenshot entry.");
        string source="evidence/screens/"+figure.Id+".png";
        if (Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(source))).ToLowerInvariant()!=figure.Sha256)
            throw new InvalidDataException("Screenshot digest changed: "+figure.Id);
        images.Add(new { id=figure.Id,title=figure.Title,alt=figure.Alt,src="screens/"+figure.Id+".png" });
    }
}
var data=new {version,updated,revision=publishedRevision,categories=SettingsCatalog.Categories,pages,articles,images};
var json=JsonSerializer.Serialize(data,new JsonSerializerOptions {PropertyNamingPolicy=JsonNamingPolicy.CamelCase});
Directory.CreateDirectory("artifacts");
File.WriteAllText("artifacts/guide.json",json);
var output=Path.Combine("artifacts","guide-"+Guid.NewGuid().ToString("N"));
Directory.CreateDirectory(output);
foreach (string file in new[]{"index.html","reader.css","reader.js","mark.svg","illustration.svg"})
    File.Copy(Path.Combine("guide",file),Path.Combine(output,file));
File.WriteAllText(Path.Combine(output,"guide-data.js"),"window.guideData="+json+";\n");
File.WriteAllText(Path.Combine(output,"version.json"),JsonSerializer.Serialize(new{version,updated,revision,pages=pages.Length,articles=articles.Length,images=images.Count}));
File.WriteAllText(Path.Combine(output,".nojekyll"),"");
if (File.Exists(gallery))
{
    Directory.CreateDirectory(Path.Combine(output,"screens"));
    foreach (var figure in JsonSerializer.Deserialize<Figure[]>(File.ReadAllBytes(gallery))!)
        File.Copy("evidence/screens/"+figure.Id+".png",Path.Combine(output,"screens",figure.Id+".png"));
}
if (Directory.Exists("_site"))
{
    var old = new DirectoryInfo("_site");
    if (old.LinkTarget!=null || !File.Exists(Path.Combine(old.FullName,"version.json"))) throw new InvalidOperationException("Unexpected output directory.");
    Directory.Move("_site","artifacts/previous-guide-"+Guid.NewGuid().ToString("N"));
}
Directory.Move(output,"_site");
Console.WriteLine($"Guide built with {pages.Length} tasks, {articles.Length} articles and {images.Count} reviewed images.");

record Figure(string Id,string Title,string Alt,string Sha256);
