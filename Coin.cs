public class Coin
{
    public static void Flip()
    {
        Console.Write("Количество бросков: ");
        int count;

        if (!int.TryParse(Console.ReadLine(), out count)
             count < 1  count > 100)
        {
            Console.WriteLine("Некорректное число!");
            return;
        }

        Random random = new Random();

        for (int i = 0; i < count; i++)
        {
            if (random.Next(0, 2) == 0)
                Console.WriteLine("Орёл");
            else
                Console.WriteLine("Решка");
        }
    }
}