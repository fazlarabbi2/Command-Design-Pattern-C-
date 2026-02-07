namespace CommandDP
{
    public class ConcreteCommand(Receiver receiver) : ICommand
    {
        private readonly Receiver _receiver = receiver;

        public void Execute()
        {
            _receiver.Action();
        }

        public void Undo()
        {
            _receiver.UndoAction();
        }

        public void Redo()
        {
            _receiver.RedoAction();
        }
    }
}
