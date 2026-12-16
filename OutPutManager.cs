namespace ConsoleManager
{
    public class OutPutManager
    {
        public static void Welcome() => Console.WriteLine("---WELCOME TO MY PROGRAM---");
        public static short FunctionList(string[] list)
        {
            Console.WriteLine("Please enter a number for the operation:");
            for (int i = 0; i < list.Length; i++)
                Console.WriteLine((i + 1) + ". " + list[i]);
            Console.WriteLine("0. Exit");
            return InputeManager.RangeInput<short>(0, (short)(list.Length + 1));
        }
        public static void Print(object message) => Console.WriteLine(message);
        public static void Print(string message, ConsoleColor color)
        {
            Console.ForegroundColor = color;
            Console.Write(message);
            Console.ResetColor();
            Console.WriteLine();
        }
    }
}
