public class Dice
{
    public static void Roll()
    {
        Console.Write("Количество граней: ");
        int sides;

        if (!int.TryParse(Console.ReadLine(), out sides)
            || sides < 2 || sides > 100)
        {
            Console.WriteLine("Некорректное число!");
            return;
        }

        Random random = new Random();
        int result = random.Next(1, sides + 1);
        Console.WriteLine("Выпало: " + result);
    }
}