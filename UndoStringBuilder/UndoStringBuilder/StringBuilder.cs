using UndoStringBuilder.UndoStringBuilder.Commands;
using UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

namespace UndoStringBuilder.UndoStringBuilder;

public class StringBuilder
{
    private readonly System.Text.StringBuilder _sb;
    private readonly Stack<IStringBuilderCommand> _commandHistory = new();

    public StringBuilder(string initialValue = "")
    {
        _sb = new System.Text.StringBuilder(initialValue);
    }

    public StringBuilder Append(string text)
    {
        var command = new AppendCommand(_sb, text);
        command.Execute();
        _commandHistory.Push(command);
        return this;
    }
    
    public StringBuilder Remove(int startIndex, int count)
    {
        var command = new RemoveCommand(_sb, startIndex, count);
        command.Execute();
        _commandHistory.Push(command);
        return this;
    }
    public StringBuilder AppendFormat(string text, params object?[] args)
    {
        var command = new AppendFormatCommand(_sb, text, args);
        command.Execute();
        _commandHistory.Push(command);
        return this;
    }

    public StringBuilder Insert(int index, string text)
    {
        var command = new InsertCommand(_sb, index, text);
        command.Execute();
        _commandHistory.Push(command);
        return this;
    }

    public StringBuilder Replace(string oldValue, string newValue)
    {
        var command = new ReplaceCommand(_sb, oldValue, newValue);
        command.Execute();
        _commandHistory.Push(command);
        return this;
    }

    public void Undo()
    {
        if (_commandHistory.Count <= 0) return;
        var command = _commandHistory.Pop();
        command.Undo();
    }

    public override string ToString()
    {
        return _sb.ToString();
    }
}
