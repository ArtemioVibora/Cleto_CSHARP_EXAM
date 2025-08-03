namespace ConsoleApp1;

using System.Text.RegularExpressions;

public class Palindrome
{
    public string Reverse(string s)
    {
        char[] arr = s.ToCharArray();
        Array.Reverse(arr);
        return new string(arr);
    }

    public string CleanString(string s)
    {
        return Regex.Replace(s.ToLower(), "[^a-z0-9]", "");
    }

    public void CompareString(string s1, string s2)
    {
        s1 = s1.ToLower();
        s2 = s2.ToLower();
        for (int i = 0; i < s1.Length; i++)
        {
            if (s1[i] != s2[i])
            {
                Console.WriteLine("Not a palindrome!");
                return;
            }
        }
        Console.WriteLine("It is a palindrome!");
        
        Console.WriteLine();
    }
}