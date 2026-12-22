namespace because_inside.ffstd;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

public class Program {
    public static void Main(string[] arg) {
        argsinput.init(arg);
    }
}

public static class argsinput 
    {
    private static string[] arg;
    private static Dictionary<string, List<string>> parsedargs;
    private static List<opt> options = new List<opt>();

    public static void init(string[] _arg)
    {
        arg = _arg;
        parse();
        options = findalloptions();
    }

    private static void parse()
    {
        foreach (string s in arg) 
        {
            int idx = 0;
            List<string> subargs = [];
            int start_quotation = -1;
            foreach (char c in s)
            {
                if (c == '"' && start_quotation == -1) {
                    start_quotation = idx;
                } else if (c == '"' && start_quotation != -1) {
                    subargs.Add(s[(start_quotation+1)..idx]);
                    start_quotation = -1;
                }

                idx++;
            }
            if (start_quotation != -1) {
                except.exit_err("cant find end quation, please try again");
            }
            parsedargs.Add(s, subargs);
        }
    }

    private static List<opt> findalloptions() 
    {   
        return Assembly.GetEntryAssembly().GetTypes()
            .Where(t => t.IsClass && !t.IsAbstract && t.IsSubclassOf(typeof(opt)))
            .Select(t => (opt)Activator.CreateInstance(t)!).ToList();
    }
}

public static class except
{
    public static void exit_err(string msg)
    {
        Console.WriteLine(msg);
        Environment.Exit(1);
    }

    public static void exit_normal(string msg)
    {
        Console.WriteLine(msg);
        Environment.Exit(0);
    }

    public static void exit_custom(string msg, int code)
    {
        Console.WriteLine(msg);
        Environment.Exit(code);
    }
}

public abstract class opt 
{
    public abstract string? Name { get; }
    public abstract List<string> alias { get; }
    public int rang = 0;

    public abstract void Run(string[] commandargs);
    public void Exit(string msg, int code = 0) 
    {
        except.exit_custom(msg, code);
    }
}

public class hello_type : opt {
    public override string? Name => "hello";
    public override List<string> alias => ["-hello", "-h"];

    public override void Run(string[] commandargs) 
    {
        foreach (string arg in commandargs) 
        {
            Console.WriteLine(arg);   
        }
    }
}