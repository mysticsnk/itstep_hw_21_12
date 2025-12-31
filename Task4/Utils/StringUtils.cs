namespace Task4.Utils;

public static class StringUtils
{
    private static string _vowels = "aeiou";
    private static string _consonants = "bcdfghjklmnpqrstvwxyz";
    
    public delegate int CountOccurrences(string s);

    public static int CountVowels(string s)
    {
        int count = 0;
        foreach(char ch in s)
            if (_vowels.Contains(char.ToLower(ch)))
                count++;
        
        return count;
    }
    
    public static int CountConsonants(string s)
    {
        int count = 0;
        foreach(char ch in s)
            if (_consonants.Contains(char.ToLower(ch)))
                count++;
        
        return count;
    }
    
    public static int CountLength(string s) => s.Length;
}