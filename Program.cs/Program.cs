using System;
using System.IO;

delegate string TextAction(string text);

class Program
{
    static void Main()
    {
        string sourceFile = "textPD25.txt";
        string resultFile = "resultPD25.txt";

        File.WriteAllText(resultFile, "");

        RunOperation(sourceFile, resultFile, UpperText);
        RunOperation(sourceFile, resultFile, SymbolsCount);
        RunOperation(sourceFile, resultFile, WordsCount);
    }

    static void RunOperation(string sourceFile, string resultFile, TextAction action)
    {
        string text = File.ReadAllText(sourceFile);

        string result = action(text);

        File.AppendAllText(resultFile, result + "\n\n");
    }

    static string UpperText(string text)
    {
        return "UPPERCASE:\n" + text.ToUpper();
    }

    static string SymbolsCount(string text)
    {
        int count = text.Length;

        return "Кількість символів: " + count;
    }

    static string WordsCount(string text)
    {
        string[] words = text.Split(
            new char[] { ' ', '\n', '\r', '\t' },
            StringSplitOptions.RemoveEmptyEntries
        );

        return "Кількість слів: " + words.Length;
    }
}