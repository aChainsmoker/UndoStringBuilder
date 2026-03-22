using UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

namespace UndoStringBuilder.UndoStringBuilder.Commands;

public class AppendFormatCommand : IStringBuilderCommand
{
    private readonly System.Text.StringBuilder _sb;
    private readonly string _appendedText;
    private readonly object?[] _args;
    private readonly int _initialLength;

    public AppendFormatCommand(System.Text.StringBuilder sb, string text, object?[] args)
    {
        _sb = sb;
        _initialLength = _sb.Length;
        _appendedText = text;
        _args = args;
    }

    public void Execute()
    {
        _sb.AppendFormat(_appendedText, _args);
    }

    public void Undo()
    {
        _sb.Length = _initialLength;
    }
}
