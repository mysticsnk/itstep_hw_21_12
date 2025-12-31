using Task4.Utils;

string coolString = "Hello frogs";
Console.WriteLine(coolString);

StringUtils.CountOccurrences? Counter = null;

Counter += StringUtils.CountVowels;
Console.WriteLine($"Vowels: {Counter(coolString)}");
Counter -= StringUtils.CountVowels;

Counter += StringUtils.CountConsonants;
Console.WriteLine($"Consonants: {Counter(coolString)}");
Counter -= StringUtils.CountConsonants;

Counter += StringUtils.CountLength;
Console.WriteLine($"Length: {Counter(coolString)}");

