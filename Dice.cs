public class Dice
{
    public static void Roll()
    {
        Random random = new Random();
        int result = random.Next(1, 7);
        Console.WriteLine("Выпало: " + result);
    }
}