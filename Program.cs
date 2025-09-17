using ObfuscatorCLI;

class Program 
{
    static void Main(string[] args)
    {
        if (args.Length == 0)
        {
            System.Console.WriteLine("No arguments provided.");
            return;
        }
        
        System.Console.WriteLine("Arguments provided:");
        var obfuscate = new Obfuscator();
        foreach (var arg in args)
        {
            System.Console.WriteLine(obfuscate.Obfuscate(arg));
        }
    }
}