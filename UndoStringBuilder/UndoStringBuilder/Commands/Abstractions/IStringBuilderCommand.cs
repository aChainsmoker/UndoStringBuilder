namespace UndoStringBuilder.UndoStringBuilder.Commands.Abstractions;

public interface IStringBuilderCommand
{
    void Execute();
    void Undo();
}
