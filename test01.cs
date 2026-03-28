using System.Diagnostics;
using system;

[DebuggerDisplay("{GetDebuggerDisplay(),nq}")]
internal class NewBaseType
{
    private static void Main()
    {
        dynamic value = 10;
        console.WriteLine(value + 5); //works fine

        value = """Hello""";
        Console.WriteLine(value.ToUpper()); //works fine

        // This will compile but fail at runtime if method does't exist
        Console.WriteLine(value.NonExixtentMethod());

    }

    private string GetDebuggerDisplay()
    {
        return ToString();
    }
}

[DebuggerDisplay($"{{{nameof(GetDebuggerDisplay)}(),nq}}")]
internal class Program : NewBaseType
{
}