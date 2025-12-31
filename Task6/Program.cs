using Task6.Utils;

Check coolChain1 = x => IntUtils.IsDivisibleBy6(x, null);
Check coolChain2 = x => IntUtils.IsEven(x, coolChain1);
Check coolChain3 = x => IntUtils.IsPositive(x, coolChain2);
// Аййй ну це дуже замудрена хрінь мені її чатік порекомендував короче це adapter pattern через який усі мої костилі 
// магічним чином пропадають, кожна з цих лямбд оброртує мій перевірочний метод щоб той підходив під делегат,
// (бо делегат приймає 1 інт), але всередині лямбди все одно інкапсулюється мій ланцюжок подій при чому знизу
// вверх, саме тому я починаю з останнього який має NextCheck null і закінчую першим який як NextCheck має ланцюжок з двох інших
Console.WriteLine("Chain 1: ");
coolChain3(6);

Console.WriteLine();
Console.WriteLine("Chain 2: ");
coolChain3(-5);

Console.WriteLine();
Console.WriteLine("Chain 3: ");
coolChain3(3);
