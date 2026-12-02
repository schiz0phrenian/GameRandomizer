while (true)
{
    Console.WriteLine("\n=== Game Randomizer ===");
    Console.WriteLine("1. Бросить кубик");
    Console.WriteLine("2. Подбросить монетку");
    Console.WriteLine("0. Выход");
    Console.Write("Выберите действие: ");

    switch (Console.ReadLine())
    {
        case "1":
            Dice.Roll();
            break;

        case "2":
            Coin.Flip();
            break;

        case "0":
            return;

        default:
            Console.WriteLine("Неверный выбор!");
            break;
    }
}