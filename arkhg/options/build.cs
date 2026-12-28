namespace ffstd.arkgh.option;

using ffstd.arkgh.manifest;

public class Build : Option 
{
    public override string Name => "build";
    public override int Arg => 1;

    public override string[] Alias => [];

    public override bool Execute(List<string> args) {
        ReaderManifest.Init();
        Console.WriteLine(ReaderManifest.manifest.Entry);
        Console.WriteLine(ReaderManifest.manifest.Name);
        Console.WriteLine(ReaderManifest.manifest.Target);
        return true;
    }
}