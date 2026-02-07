namespace CommandDP
{
    public class Receiver
    {
        private int _counter;

        public void Action()
        {
            _counter++;
            Console.WriteLine($"Receiver Invoked. Counter: {_counter}");
        }

        public void UndoAction()
        {
            _counter--;
            Console.WriteLine($"Receiver Undone. Counter: {_counter}");
        }

        public void RedoAction()
        {
            _counter++;
            Console.WriteLine($"Receiver Redone. Counter: {_counter}");
        }
    }
}
