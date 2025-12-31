using System.IO;

namespace Task5.Utils;

public delegate void StringAction(string s);
public static class StringUtils
{
    
    public static void Print(string s) => Console.WriteLine(s);

    public static void SaveToFile(string s)
    {
        File.WriteAllText("log.txt", s);
        // Файлік створиться у Task5\bin\Debug\net10.0\log.txt бо с# збочинець
    }
}