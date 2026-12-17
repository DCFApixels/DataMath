using System.Text;
using DataMath.CodeGen;

bool check = args is ["--check"];
if (args.Length != 0 && !check)
{
    Console.Error.WriteLine("Usage: DataMath.CodeGen [--check]");
    return 2;
}

// Resolve relative to the tool so "dotnet run --project ..." works from any directory.
var repo = new DirectoryInfo(AppContext.BaseDirectory);
while (repo != null && !File.Exists(Path.Combine(repo.FullName, "DataMath.csproj")))
    repo = repo.Parent;
if (repo == null)
    throw new InvalidOperationException("Run the generator from the DataMath checkout.");

var output = Path.Combine(repo.FullName, "src", "Matrices", "Generated");
var files = new Dictionary<string, string>();
foreach (string scalar in MatrixGenerator.Scalars)
    files.Add($"{scalar}.matrices.g.cs", MatrixGenerator.Render(scalar));

if (!check)
    Directory.CreateDirectory(output);
int changes = 0;
foreach (var (name, source) in files)
{
    string path = Path.Combine(output, name);
    if (File.Exists(path) && File.ReadAllText(path).ReplaceLineEndings("\n") == source)
        continue;

    changes++;
    Console.WriteLine($"{(check ? "Stale" : "Writing")} {name}");
    if (!check)
        File.WriteAllText(path, source, new UTF8Encoding(false));
}

if (Directory.Exists(output))
{
    foreach (string path in Directory.EnumerateFiles(output, "*.matrices.g.cs"))
    {
        if (files.ContainsKey(Path.GetFileName(path))) continue;
        Console.Error.WriteLine($"Unexpected generated file: {path}");
        return 1;
    }
}
Console.WriteLine($"{files.Count} files, {changes} differences.");
return check && changes != 0 ? 1 : 0;
