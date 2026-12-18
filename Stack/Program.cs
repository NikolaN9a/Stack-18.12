namespace Stack
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter expression: ");
            string expression = Console.ReadLine();

            Stack<char> stack = new Stack<char>();
            bool isCorrect = true;

            foreach (char symbol in expression)
            {
                if (symbol == '(' || symbol == '[' || symbol == '{')
                {
                    stack.Push(symbol);
                }
                else if (symbol == ')' || symbol == ']' || symbol == '}')
                {
                    if (stack.Count == 0)
                    {
                        isCorrect = false;
                        break;
                    }

                    char last = stack.Pop();

                    if ((symbol == ')' && last != '(') ||
                        (symbol == ']' && last != '[') ||
                        (symbol == '}' && last != '{'))
                    {
                        isCorrect = false;
                        break;
                    }
                }
            }

            if (stack.Count != 0)
            {
                isCorrect = false;
            }

            if (isCorrect)
            {
                Console.WriteLine("Correct brackets!");
            }
            else
            {
                Console.WriteLine("Incorrect brackets!");
            }
        }
    }
}
