class Game
{
    private string[] choices = { "Камень", "Ножницы", "Бумага", "Ящерица", "Спок" };
    private Random random = new Random();

    public void Start()
    {
        Console.WriteLine(" Камень x Ножницы x Бумага x Ящерица x Спок (OwO)");

        while (true)
        {
            Console.Write("\nВыбери: \n1-Камень \n2-Ножницы \n3-Бумага " +
                "\n4-Ящерица \n5-Спок \n0-Выход\n \n(m;_ _)m -> ");

            int player = PlayerInput();

            if (player == 0) break;

            int computer = random.Next(1, 6);

            Console.WriteLine($"\nИгрок: {choices[player - 1]} | Компьютер: {choices[computer - 1]}");

            string res = GetResult(player, computer);
            Console.WriteLine(res);
        }

        Console.WriteLine("\nИгра завершена (x_x)(x_x)(x_x)");
        Thread.Sleep(1000);
    }

    private int PlayerInput()
    {
        while (true)
        {
            string input = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(input))
            {
                Console.Write("\nПустой ввод! Введите чимсло от 0 до 5: (o_O)!!!!!!!");
                continue;
            }

            if (int.TryParse(input, out int num) && num >= 0 && num <= 5)
            {
                return num;
            }

            Console.WriteLine("\nОшибка ввода! Введите число от 0 до 5: (o_O)\n");
        }
    }

    private string GetResult(int player, int computer)
    {
        if (player == computer)
            return "Ничья! (-_-)(-_-)(-_-)";

        if ((player == 1 && (computer == 2 || computer == 4)) ||
            (player == 2 && (computer == 3 || computer == 4)) ||
            (player == 3 && (computer == 1 || computer == 5)) ||
            (player == 4 && (computer == 3 || computer == 5)) ||
            (player == 5 && (computer == 1 || computer == 2)))
            return "Ты победил! ＼(*w*)／＼(*w*)／＼(*w*)／";

        return "Компьютер победил (T_T)(T_T)(T_T)";
    }
}
