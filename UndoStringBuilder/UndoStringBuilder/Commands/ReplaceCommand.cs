using UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

namespace UndoStringBuilder.UndoStringBuilder.Commands;

public class ReplaceCommand : IStringBuilderCommand
{
    private readonly System.Text.StringBuilder _sb;
    private readonly string _oldValue;
    private readonly string _newValue;

    public ReplaceCommand(System.Text.StringBuilder sb, string oldValue, string newValue)
    {
        _sb = sb;
        _oldValue = oldValue;
        _newValue = newValue;
    }

    public void Execute()
    {
        _sb.Replace(_oldValue, _newValue);
    }

    public void Undo()
    {
        _sb.Replace(_newValue, _oldValue);
    }
}
