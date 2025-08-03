namespace ConsoleApp1;

//Displays the errors
public class Display
{
    public void DisplayMenu()
    {
        Console.WriteLine("========================================");
        Console.WriteLine("           Final Exam for CSharp        ");
        Console.WriteLine("----------------------------------------");
        Console.WriteLine("<1> Multiplication Table");
        Console.WriteLine("<2> Palindrome ");
        Console.WriteLine("<3> Fibonacci ");
        Console.WriteLine("<4> Exit ");
        Console.WriteLine("========================================");
        Console.Write("Choice: ");
    }

    public void DisplayError(int type)
    {
        switch (type)
        {
            case 1:
                Console.WriteLine("Error: INVALID INPUT");
                break;
            case 2:
                Console.WriteLine("Error: INVALID NUMBER!");
                Console.WriteLine("Must be in range between 1 and 4");
                break;
            case 3:
                Console.WriteLine("Error: Please put a positive number");
                Console.WriteLine("Negative numbers are not allowed");
                break;
        }
    }
}