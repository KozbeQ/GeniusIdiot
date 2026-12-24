public class MainClass
{
    public static void Main()
    {
        string userName = askName();

        int rightAnswerscount = 0;

        Console.WriteLine("Хочешь начать?");
        string userFirstAnswer = Console.ReadLine();
        if (userFirstAnswer != "Да" && userFirstAnswer != "да" && userFirstAnswer != "Нет" && userFirstAnswer != "нет")
            Console.WriteLine("Ответь, Да или Нет");
        else if (userFirstAnswer == "Нет" || userFirstAnswer == "нет")
            Console.WriteLine("Ну и ладно :))!");
        else if (userFirstAnswer == "да" || userFirstAnswer == "Да")
            startGame(rightAnswerscount, userName);

        static void startGame(int rightAnswerscount, string userName)
        {
            rightAnswerscount = 0;
            List<string> questions = new List<string>() { "Сколько будет 2 + 2, умноженное на 2", "Бревно нужно распилить на 10 частей. Сколько нужно сделать распилов?", "На двух руках 10 пальцев. Сколько на 5 руках", "Укол делают каждые 30 минут. Сколько нужно минут для трех уколов?", "5 свечей горело, 2 потухли. Сколько свечей осталось?" };
            List<int> rightAnswers = new List<int>() { 6, 9, 25, 60, 2 };
            int answerCount = questions.Count();
            rightAnswerscount = startTest(questions, rightAnswers, rightAnswerscount);


            verdict(userName, rightAnswerscount);

            System.IO.File.AppendAllText("results.txt", $"{userName} — {rightAnswerscount}" + Environment.NewLine);

            Console.WriteLine("Хочешь посмотреть результаты предыдущих игр?");
            string userResultCheckAnswer = Console.ReadLine();
            Console.WriteLine("");
            if (userResultCheckAnswer != "Да" && userResultCheckAnswer != "да" && userResultCheckAnswer != "Нет" && userResultCheckAnswer != "нет")
                Console.WriteLine("Ответь, Да или Нет");
            else if (userResultCheckAnswer == "да" || userResultCheckAnswer == "Да")
            {
                foreach (string a in (System.IO.File.ReadAllLines("results.txt")))
                    Console.WriteLine(a + " балла");
            }
            else if (userResultCheckAnswer == "Нет" || userResultCheckAnswer == "нет")
                Console.WriteLine("Ну ладно.");

            Console.WriteLine(" ");

            Console.WriteLine("Ты хочешь повторить попытку?");
            string userFinishAnswer = Console.ReadLine();
            if (userFinishAnswer != "Да" && userFinishAnswer != "да" && userFinishAnswer != "Нет" && userFinishAnswer != "нет")
                Console.WriteLine("Ответь, Да или Нет");
            else if (userFinishAnswer == "да" || userFinishAnswer == "Да")
                startGame(rightAnswerscount, userName);
            else if (userFinishAnswer == "Нет" || userFinishAnswer == "нет")
                Console.WriteLine("КОНЕЦ! :))");



        }
        static int startTest(List<string> questions, List<int> rightAnswers, int rightAnswerscount)
        {
            Random randomQuestion = new Random();
            List<int> oldRandom = new List<int> { 10, 10, 10, 10, 10 };
            rightAnswerscount = 0;
            for (int i = 0; i < questions.Count(); i++)
            {
                int randomId = randomQuestion.Next(questions.Count);
                while (oldRandom[0] == randomId || oldRandom[1] == randomId || oldRandom[2] == randomId || oldRandom[3] == randomId || oldRandom[4] == randomId)
                {
                    randomId = randomQuestion.Next(questions.Count);
                }
                Console.WriteLine(questions[randomId]);
                int userAnswer = 0;
                bool correctInput = false;
                while (!correctInput)
                {
                    Console.Write("Твой ответ: ");
                    string input = Console.ReadLine();

                    if (int.TryParse(input, out userAnswer))
                    {
                        correctInput = true;
                    }
                    else
                    {
                        Console.WriteLine("Введи только цифры!");
                    }
                }
                if (userAnswer == rightAnswers[randomId])
                {
                    rightAnswerscount++;
                }
                oldRandom[i] = randomId;
            }
            return rightAnswerscount;

        }
    }
    static string askName()
    {
        Console.WriteLine("Введи свое имя");
        return Console.ReadLine();
    }
    static void verdict(string userName, int rightAnswersCount)
    {
        Console.WriteLine(" ");
        Console.Write(userName + ", поздравляю тебя, твой диагноз - ");

        switch (rightAnswersCount)
        {
            case 0: Console.WriteLine("Идиот!"); break;
            case 1: Console.WriteLine("Кретин!"); break;
            case 2: Console.WriteLine("Дурак!"); break;
            case 3: Console.WriteLine("Нормальный!"); break;
            case 4: Console.WriteLine("Талант!"); break;
            case 5: Console.WriteLine("Гений!"); break;
        }
        Console.WriteLine(" ");

    }
}





