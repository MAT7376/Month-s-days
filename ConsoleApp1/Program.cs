//Amin Torabi
//Dec 6
//It's gonna tell you how many days we have in each month
Console.Clear();
Console.ForegroundColor=ConsoleColor.Red;
Console.WriteLine("Tap to start");
Console.ResetColor();
Console.ReadKey(true);
await Task.Delay(2000);
Console.Clear();
try
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.Write("Number of the month: ");
    Console.ResetColor();
    var number=Convert.ToInt32(Console.ReadLine());
    if(number<=0)
    {
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("There's no month");
        Console.ResetColor();
    }
    else if(number<=6)
        Console.WriteLine("There are 31 days");
    else if(number<=11)
        Console.WriteLine("There are 30 days");
    else if(number<=12)
        Console.WriteLine("There are 29 days");
    else
    {
        Console.ForegroundColor=ConsoleColor.Red;
        Console.WriteLine("There's no month");
        Console.ResetColor();
    }
}
catch(FormatException)
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please enter a number");
}
catch(OverflowException)
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please a correct amoung of number");
}
catch
{
    Console.ForegroundColor=ConsoleColor.Red;
    Console.WriteLine("Invalid input, please try again");
    Console.ResetColor();
}
finally
{
    Console.ForegroundColor=ConsoleColor.Blue;
    Console.WriteLine("\nGood luck!");
    Console.ResetColor();
}
//The whole project is done