public class Coin
{
    public static void Flip()
    {
        Random random = new Random();
        int result = random.Next(0, 2);

        if (result == 0)
            Console.WriteLine("Орёл");
        else
            Console.WriteLine("Решка");
    }
}