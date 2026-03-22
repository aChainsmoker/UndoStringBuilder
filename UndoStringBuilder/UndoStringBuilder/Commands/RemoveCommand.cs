using UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

namespace UndoStringBuilder.UndoStringBuilder.Commands;

public class RemoveCommand : IStringBuilderCommand
{
    private readonly System.Text.StringBuilder _sb;
    private readonly int _startIndex;
    private readonly int _count;
    private readonly string _removedText;

    public RemoveCommand(System.Text.StringBuilder sb, int startIndex, int count)
    {
        _sb = sb;
        _startIndex = startIndex;
        _count = count;
        _removedText = sb.ToString(startIndex, count);
    }

    public void Execute()
    {
        _sb.Remove(_startIndex, _count);
    }

    public void Undo()
    {
        _sb.Insert(_startIndex, _removedText);
    }
}
