namespace LabWork5
{
    /// <summary>
    /// Статический класс, содержащий методы для проверки вводимых данных.
    /// </summary>
    public static class InputValue
    {
        /// <summary>
        /// Считает ввод с клавиатуры и проверяет правильность ввода целочисленного числа
        /// </summary>
        public static int CheckInt(string msg)
        {
            int x;
            Console.Write(msg);
            while (!int.TryParse(Console.ReadLine(), out x))
                Console.Write("Ошибка! Введите целое число: ");
            return x;
        }


        /// <summary>
        /// Считает ввод с клавиатуры и проверяет правильность ввода целочисленного числа
        /// Также проверяет минимальное и максимальное число
        /// </summary>
        public static int Check_Int(int min, int max)
        {
            while (true)
            {
                if (!int.TryParse(Console.ReadLine(), out int x) || x < min || x > max)
                {
                    Console.Write($"Введите число от {min} до {max}: ");
                    continue;
                }
                return x;
            }
        }

        /// <summary>
        /// Считает ввод с клавиатуры и проверяет правильность числа с плавующий точкой
        /// </summary>
        public static double СheckDouble()
        {
            double x;
            while (!double.TryParse(Console.ReadLine(), out x))
            {
                Console.Write("Ошибка! Введите число: ");
            }
            return x;
        }

        /// <summary>
        /// Проверяет правильность ввода массива
        /// </summary>
        public static int CheckArray()
        {
            int n;
            Console.Write("Введите длину массива (>0): ");
            while (!int.TryParse(Console.ReadLine(), out n) || n <= 0)
                Console.Write("Ошибка. Введите положительное: ");
            return n;
        }
    }
}