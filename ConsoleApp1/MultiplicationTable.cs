namespace ConsoleApp1;

public class MultiplicationTable
{
    public void ShowTable()
    {
        Console.WriteLine();
        Console.WriteLine("------------------------------------------------------------------------------------------");
        for (int i = 1; i <= 10; i++)
        {
            for (int j = 1; j <= 10; j++)
            {
                Console.Write(i * j + "\t");
            }
            Console.WriteLine();
        }
        Console.WriteLine("------------------------------------------------------------------------------------------");
        Console.WriteLine();
    }
}