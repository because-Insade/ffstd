namespace ffstd.arkgh.manifest;

using System.IO;

public static class ReaderManifest 
{
    private static bool IsInited = false;
    private static string PathToManifest = "";
    public static Manifest manifest { get; private set; } = new Manifest();

    public static void Init()
    {
        if (IsInited) 
        {
            return;
        }

        PathToManifest = Path.Combine(Environment.CurrentDirectory, "./arkgh.manifest");

        try 
        {
            string[] lines = File.ReadAllLines(PathToManifest);
            foreach (string line in lines) {
                if (string.IsNullOrWhiteSpace(line) || line.TrimStart().StartsWith(';')) continue;

                int index_equal = line.IndexOf("=");
                if (index_equal == -1) return; // todo

                string key = line[..index_equal].ToLower().Trim();
                string value = line[(index_equal + 1)..].Trim();

                if (value.StartsWith('"') && value.EndsWith('"')) 
                {
                    value = value[1..^1];
                }

                if (key == "name") 
                {
                    manifest.setName(value);
                }

                if (key == "entry")
                {
                    manifest.setEntry(value);
                }

                if (key == "target")
                {
                    manifest.setTarget(value);
                }
            }
            
            if (!manifest.CheckComplited()) 
            {
                return; // todo
            }
            
            IsInited = true;
        } 
        catch (Exception e)
        {
            Console.WriteLine($"Unknown exception: {e}");
        }
    }
}

public class Manifest 
    {

    public void setName(string name) => Name = name;
    public void setEntry(string entry) => Entry = entry;
    public void setTarget(string target) => Target = target;
    public bool CheckComplited() 
    {
        if (Name == null || Entry == null || Target == null) return false;
        return !string.IsNullOrWhiteSpace(Name) && !string.IsNullOrWhiteSpace(Entry) && !string.IsNullOrWhiteSpace(Target);
    }

    public string? Name { get; private set; }
    public string? Entry { get; private set; }
    public string? Target { get; private set; }
} 