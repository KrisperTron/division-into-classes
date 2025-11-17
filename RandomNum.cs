namespace LabWork5
{
    /// <summary>
    /// Статический класс, содержащий методы для игры по отгадыванию ответа
    /// Содержит методы Task и GuessNumber
    /// </summary>
    public static class RandomNum
    {
        /// <summary>
        /// Вычисляет значение функции по заданному параметру a
        /// </summary>
        /// <param name="a"> Параметр функции (целое число, интерпретируется как градусы) </param>
        /// <returns> Округлённое до 2 знаков значение функции </returns>
        public static double Task(int a)
        {
            const double E = Math.E;
            double sinA = Math.Sin(a * Math.PI / 180);
            double tgA = Math.Tan(a * 2 * Math.PI / 180);
            double logE = Math.Log(Math.Pow(E, 2), 3);
            return Math.Round((sinA + tgA) / Math.Sqrt(logE), 2);
        }


        /// <summary>
        /// Процесс угадывания: даёт пользователю 3 попытки ввести значение и сравнивает с ответом correctAnswer
        /// Использует метод СheckDouble из класса InputValue
        /// </summary>
        /// <param name="correctAnswer"> Правильное значение функции </param>
        /// <returns> true при удаче, иначе false </returns>
        public static bool GuessNumber(double correctAnswer)
        {
            for (int i = 3; i > 0; i--)
            {
                Console.Write($"Введите ваш ответ ({i} попытки): ");
                if (InputValue.СheckDouble() == correctAnswer)
                    return true;
                Console.WriteLine("Неверно!");
            }
            return false;
        }
    }
}