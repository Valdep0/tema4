class Class
{
    static void Main()
    {
        try
        {
            Console.Write("Введите число: ");
            string input = Console.ReadLine();

            int number = int.Parse(input);

            Console.Write("Введите делитель: ");
            int divisor = int.Parse(Console.ReadLine());

            int result = number / divisor;
            Console.WriteLine($"Результат деления: {result}");
        }
        catch (FormatException)
        {
            Console.WriteLine("Ошибка: Это не число!");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Ошибка: Нельзя делить на ноль!");
        }
        finally
        {
            Console.WriteLine("Деление завершено!");
        }
    }
}