using System;
using System.Diagnostics;

namespace LabWork5
{
    /// <summary>
    /// Класс для работы с массивами
    /// </summary>
    public class ArrayWorker
    {
        private int _count;
        private int[] _array;

        /// <summary>
        /// Конструктор без параметров (по умолчанию 10 элементов)
        /// </summary>
        public ArrayWorker()
        {
            _count = 10;
            _array = new int[_count];
            InitializeRandom();
        }

        /// <summary>
        /// Конструктор с параметрами
        /// </summary>
        /// <param name="count">Количество элементов в массиве</param>
        public ArrayWorker(int count)
        {
            if (count <= 0)
                throw new ArgumentException("Количество элементов должно быть положительным");
            
            _count = count;
            _array = new int[_count];
            InitializeRandom();
        }

        /// <summary>
        /// Свойство для получения количества элементов
        /// </summary>
        public int Count
        {
            get { return _count; }
        }

        /// <summary>
        /// Свойство для получения массива (только чтение)
        /// </summary>
        public int[] Array
        {
            get { return _array; }
        }

        /// <summary>
        /// Инициализация массива случайными числами
        /// </summary>
        private void InitializeRandom()
        {
            Random rnd = new Random();
            for (int i = 0; i < _count; i++)
                _array[i] = rnd.Next(0, 100);
        }

        /// <summary>
        /// Создает копию массива
        /// </summary>
        /// <returns> Новый массив с теми же значениями </returns>
        public int[] CloneArray()
        {
            int[] copy = new int[_count];
            for (int i = 0; i < _count; i++)
                copy[i] = _array[i];
            return copy;
        }

        /// <summary>
        /// Выводит массив в консоль
        /// </summary>
        public void PrintArray()
        {
            if (_count > 10)
            {
                Console.WriteLine("[Слишком длинный]");
            }
            else
                Console.WriteLine("[ " + string.Join(", ", _array) + " ]");
        }

        /// <summary>
        /// Сортировка пузырьком
        /// </summary>
        /// <returns> Отсортированная копия массива </returns>
        public int[] BubbleSort()
        {
            int[] arr = CloneArray();
            for (int i = 0; i < _count - 1; i++)
                for (int j = 0; j < _count - i - 1; j++)
                    if (arr[j] > arr[j + 1])
                        Swap(arr, j, j + 1);
            return arr;
        }

        /// <summary>
        /// Сортировка выбором
        /// </summary>
        /// <returns> Отсортированная копия массива </returns>
        public int[] SelectionSort()
        {
            int[] arr = CloneArray();
            for (int i = 0; i < _count - 1; i++)
            {
                int min = i;
                for (int j = i + 1; j < _count; j++)
                    if (arr[j] < arr[min]) 
                        min = j;
                Swap(arr, i, min);
            }
            return arr;
        }

        /// <summary>
        /// Обмен элементов массива
        /// </summary>
        /// <param name="arr"> Массив </param>
        /// <param name="i"> Индекс первого элемента  </param>
        /// <param name="j"> Индекс второго элемента </param>
        private void Swap(int[] arr, int i, int j)
        {
            int t = arr[i];
            arr[i] = arr[j];
            arr[j] = t;
        }
    }
}