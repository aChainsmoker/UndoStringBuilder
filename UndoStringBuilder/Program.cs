using UndoStringBuilder.UndoStringBuilder;

namespace UndoStringBuilder;

class Program
{
    static void Main(string[] args)
    {
        var sb1 = new StringBuilder("test");
        sb1.Append("1");
        sb1.Append("2");
        sb1.Append("3");
        Console.WriteLine($"Append: {sb1}");
        sb1.Undo();
        sb1.Undo();
        Console.WriteLine($"Append + Undo: {sb1}");

        var sb2 = new StringBuilder("Hello World");
        sb2.Remove(5, 6);
        Console.WriteLine($"Remove: {sb2}");
        sb2.Undo();
        Console.WriteLine($"Remove + Undo: {sb2}"); 
        
        var sb3 = new StringBuilder("He!");
        sb3.Insert(2, "llo");
        Console.WriteLine($"Insert: {sb3}");
        sb3.Undo();
        Console.WriteLine($"Insert + Undo: {sb3}"); 
        
        var sb4 = new StringBuilder("Hello World");
        sb4.Replace("World", "Replaced World");
        Console.WriteLine($"Replace: {sb4}"); 
        sb4.Undo();
        Console.WriteLine($"Replace + Undo: {sb4}"); 

        var sb5 = new StringBuilder("Value: ");
        sb5.AppendFormat("{0} + {1} = {2}", 1, 2, 3);
        Console.WriteLine($"AppendFormat: {sb5}");
        sb5.Undo();
        Console.WriteLine($"AppendFormat + Undo: {sb5}"); 
    }
}
