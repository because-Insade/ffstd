namespace ffstd.arkgh.option;

using System.Reflection;
using System.IO;
using ffstd.arkgh.manifest;

public abstract class Option 
{
    // Name
    public abstract string Name { get; }
    public abstract string[] Alias {get;}
    // return n args into Execute
    public abstract int Arg {get;}
    // We need to return did your code run
    public abstract bool Execute(List<string> args);
}

public static class OptionManager 
{
    private static List<string> Args = new List<string>();
    private static Assembly? Asm;
    private static Dictionary<string, Option> Options = new Dictionary<string, Option>();
    private static bool IsInited = false;
    public static void Init(List<string> _args)
    {
        if (!IsInited) 
        {
            IsInited = true;
        } 
        Args = _args;
        Asm = Assembly.GetExecutingAssembly();
        Options = FindAllOptions();
        Run();
    }

    public static void Run()
    {
        if (!IsInited) 
        {
            return;
        }

        for (int idx = 0; idx < Args.Count; idx++)
        {
            string arg = Args[idx];
            if (Options.TryGetValue(arg, out Option? option)) 
            {
                if (idx + option.Arg >= Args.Count)
                {
                    Console.WriteLine($"Error: Command '{arg}' expects {option.Arg} argument(s).");
                    return;
                }
                int start = idx + 1;
                int end = start + option.Arg;
                
                List<string> CommandArgs = Args[start..end].ToList();

                if (!option.Execute(CommandArgs)) 
                {
                    Console.WriteLine($"Command '{arg}' failed.");
                } 

                idx+=option.Arg;
            } 
            else 
            {
                Console.WriteLine($"Unknown command: {arg}");
            }
        }
    }

    private static Dictionary<string, Option> FindAllOptions()
    {
        // get all option in this assembly
        var optionMap = new Dictionary<string, Option>(StringComparer.OrdinalIgnoreCase);
        var optionTypes = Asm!.GetTypes().Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(Option)));

        foreach (Type type in optionTypes) 
        {
            if (Activator.CreateInstance(type) is Option inst) 
            {
                optionMap[inst.Name] = inst;
                foreach (string alias in inst.Alias)
                {
                    optionMap[alias] = inst;
                }
            }
        }

        return optionMap;
    }
}