public class Coin
{
    public static void Flip()
    {
        // Ввод количества бросков
        Console.Write("Количество бросков: ");
        int count;

        // Проверка корректности ввода
        if (!int.TryParse(Console.ReadLine(), out count)
            || count < 1 || count > 100)
        {
            Console.WriteLine("Некорректное число!");
            return;
        }

        // Создание генератора случайных чисел
        Random random = new Random();

        // Выполнение бросков монетки
        for (int i = 0; i < count; i++)
        {
            // Определение стороны монетки
            if (random.Next(0, 2) == 0)
                Console.WriteLine("Орёл");
            else
                Console.WriteLine("Решка");
        }
    }
}