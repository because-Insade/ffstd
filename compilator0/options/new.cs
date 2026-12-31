namespace ffstd.arkgh.option;

public class NewProject : Option
    {
    public override string Name => "new";
    public override int Arg => 1;

    public override string[] Alias => [];

    public override bool Execute(List<string> args)
    {   
        string Name = args[0] ?? "Project";
        // here creating arkgh.toml & Program.ff with based code
        string path = Path.Combine(Environment.CurrentDirectory, "./arkgh.manifest");
        string data = """
        [package]
        """ + $"\nname = \"{Name}\"\n" + """
        version = 0.1.0
        entry = "./src/main.ff"

        [build]
        target = "native"
        """;
        File.WriteAllText(path, data);

        Directory.CreateDirectory(Path.Combine(Environment.CurrentDirectory, "src"));
        path = Path.Combine(Environment.CurrentDirectory, "./src/main.ff");
        data = """
        # System::Console

        struct program |

        program.main (none) >> none
            log("Hello, World!");
        |
        """;
        File.WriteAllText(path, data);
        return true;
    }
}