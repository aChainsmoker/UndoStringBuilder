using UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

namespace UndoStringBuilder.UndoStringBuilder.Commands;

public class InsertCommand : IStringBuilderCommand
{
    private readonly System.Text.StringBuilder _sb;
    private readonly int _index;
    private readonly string _text;

    public InsertCommand(System.Text.StringBuilder sb, int index, string text)
    {
        _sb = sb;
        _index = index;
        _text = text;
    }

    public void Execute()
    {
        _sb.Insert(_index, _text);
    }

    public void Undo()
    {
        _sb.Remove(_index, _text.Length);
    }
}
