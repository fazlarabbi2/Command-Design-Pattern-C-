namespace CommandDP
{
    public class Invoker
    {
        private ICommand? _command;
        private readonly Stack<ICommand> _undoStack = new();
        private readonly Stack<ICommand> _redoStack = new();

        public void SetCommand(ICommand command)
        {
            _command = command;
        }

        public void ExecuteCommand()
        {
            if (_command is null)
            {
                throw new InvalidOperationException("No command has been set.");
            }

            _command.Execute();
            _undoStack.Push(_command);
            _redoStack.Clear();
        }

        public void Undo()
        {
            if (_undoStack.Count == 0)
            {
                return;
            }

            ICommand command = _undoStack.Pop();
            command.Undo();
            _redoStack.Push(command);
        }

        public void Redo()
        {
            if (_redoStack.Count == 0)
            {
                return;
            }

            ICommand command = _redoStack.Pop();
            command.Redo();
            _undoStack.Push(command);
        }
    }
}
