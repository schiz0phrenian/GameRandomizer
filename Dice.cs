public class Dice
{
    public static void Roll()
    {
        // Ввод количества граней кубика
        Console.Write("Количество граней: ");
        int sides;

        // Проверка корректности введенного значения
        if (!int.TryParse(Console.ReadLine(), out sides)
            || sides < 2 || sides > 100)
        {
            Console.WriteLine("Некорректное число!");
            return;
        }

        // Генерация случайного числа
        Random random = new Random();
        int result = random.Next(1, sides + 1);

        // Вывод результата броска
        Console.WriteLine("Выпало: " + result);
    }
}