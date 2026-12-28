namespace ffstd.arkgh;

using ffstd.arkgh.option;

public static class Program
{
    public static void Main(string[] args) 
    {
        OptionManager.Init(args.ToList());
    }
}