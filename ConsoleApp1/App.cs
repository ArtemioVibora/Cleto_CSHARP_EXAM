namespace ConsoleApp1;

// This app does 3 things Fib
// Multiplication table
// Palindrome
// Fibonnaci sequence

public class App
{
    
    static MultiplicationTable _multiplicationTable = new MultiplicationTable();
    static Palindrome _palindrome = new Palindrome();
    static Fib _fib = new Fib();
    static Display _display = new Display();

    public App()
    {
        RunProgram();
    }

    public void RunProgram()
    {
        int choice;
        string word;
        string word2;
        int number;
        
        bool flag = true;
        while (flag)
        {
            try
            {
                _display.DisplayMenu();
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        _multiplicationTable.ShowTable();
                        break;
                    case 2:
                        Console.Write("Enter string: ");
                        word = Console.ReadLine();
                        word = _palindrome.CleanString(word);
                        word2 = _palindrome.Reverse(word);
                        _palindrome.CompareString(word, word2);
                        break;
                    case 3:
                        number = _fib.PromptInteger();
                        _fib.ShowFib(number);
                        break;
                    case 4:
                        flag = false;
                        break;
                    default:
                        _display.DisplayError(1);
                        break;
                }
            }
            //Used generic exception here
            catch (Exception e)
            {
                _display.DisplayError(2);
                Console.WriteLine(e.Message);
            }
        }
    }
}