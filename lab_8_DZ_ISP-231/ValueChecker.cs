internal class ValueChecker
{
    public void CheckType(object input)
    {
        if (input is int) { Console.WriteLine("Вывод: значимый тип int"); }
        else if (input is string) { Console.WriteLine("Вывод: ссылочный типstring"); }
    }
}

