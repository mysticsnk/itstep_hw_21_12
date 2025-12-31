using Task5.Utils;

string coolString = "Hello frogs";

StringAction? action = null;

action += StringUtils.Print;
action += StringUtils.SaveToFile;

action(coolString);