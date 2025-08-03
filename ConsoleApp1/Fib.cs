namespace ConsoleApp1;

public class Fib
{
    public static Display _display = new Display();
    
    //This is to filter any unwanted numbers
    public int PromptInteger()
    {
        int number;
        while (true)
        {
            try
            {
                Console.Write("Please enter a number: ");
                number = Convert.ToInt32(Console.ReadLine());

                if (number < 0)
                {
                    _display.DisplayError(3);
                    continue;
                }
                else
                {
                    break;
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e);
                continue;
            }
            
        }
        return number;
    }

    public int Fibonacci(int n)
    {
        if (n == 1)
        {
            return 1;
        }
        if (n == 0)
        {
            return 0;
        }
        return Fibonacci(n - 1) + Fibonacci(n - 2);
    }

    public void ShowFib(int n)
    {
        Console.WriteLine();
        Console.WriteLine("------------------------------------------------------------");
        Console.Write("Fibonacci Sequence: ");
        for (int i = 0; i <= n; i++)
        {
            if (i == n)
            {
                Console.WriteLine(Fibonacci(i));
            }
            else
            {
                Console.Write(" " + Fibonacci(i) + ", ");
            }
        }
        Console.WriteLine("------------------------------------------------------------");
        Console.WriteLine();
    }
}