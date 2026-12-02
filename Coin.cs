public class Coin
{
    public static void Flip()
    {
        Random random = new Random();
        int result = random.Next(0, 2);
    }
}