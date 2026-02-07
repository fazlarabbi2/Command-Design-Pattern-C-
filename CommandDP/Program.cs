namespace CommandDP
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Receiver receiver = new();
            ICommand command = new ConcreteCommand(receiver);
            Invoker invoker = new();

            invoker.SetCommand(command);

            invoker.ExecuteCommand();
            invoker.ExecuteCommand();
            invoker.Undo();
            invoker.Redo();
        }
    }
}
