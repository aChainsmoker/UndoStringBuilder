using UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

namespace UndoStringBuilder.UndoStringBuilder.Commands;

public class AppendCommand : IStringBuilderCommand
{
    private readonly System.Text.StringBuilder _sb;
    private readonly string _appendedText;

    public AppendCommand(System.Text.StringBuilder sb, string text)
    {
        _sb = sb;
        _appendedText = text;
    }

    public void Execute()
    {
        _sb.Append(_appendedText);
    }

    public void Undo()
    {
        _sb.Remove(_sb.Length - _appendedText.Length, _appendedText.Length);
    }
}
