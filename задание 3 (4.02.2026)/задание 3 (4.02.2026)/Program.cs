using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("ПРОГРАММА ДЛЯ ВЫЧИСЛЕНИЯ СУММЫ ЧИСЕЛ");
        Console.WriteLine("Вводите числа по одному. Для завершения введите 0.");

        double totalSum = 0;  // Общая сумма всех чисел
        int count = 0;         // Количество введенных чисел
        bool continueInput = true;  // Флаг для продолжения ввода

        Console.WriteLine("Начинаем ввод чисел:");
        Console.WriteLine("----------------------");

        while (continueInput)
        {
            try
            {
                Console.Write("Введите число (0 для завершения): ");
                string input = Console.ReadLine();
                double number = double.Parse(input);  // Парсим как дробное число

                if (number == 0)
                {
                    // Если пользователь ввел 0, завершаем ввод
                    continueInput = false;
                    Console.WriteLine("Вы ввели 0. Ввод чисел завершен.");
                }
                else
                {
                    // Если введено не 0, добавляем к сумме
                    totalSum = totalSum + number;  // Увеличиваем сумму
                    count = count + 1;             // Увеличиваем счетчик чисел

                    Console.WriteLine($"Добавлено: {number}");
                    Console.WriteLine($"Текущая сумма: {totalSum}");
                    Console.WriteLine($"Всего чисел: {count}");
                    Console.WriteLine("----------------------");
                }
            }
            catch (FormatException)
            {
                // Ошибка, если ввели не число
                Console.WriteLine("Ошибка! Вы ввели не число.");
                Console.WriteLine("Пожалуйста, вводите только числа (например: 5, 3.14, -10).");
                Console.WriteLine("Попробуйте еще раз.");
                Console.WriteLine("----------------------");
            }
            catch (OverflowException)
            {
                // Ошибка, если число слишком большое
                Console.WriteLine("Ошибка! Число слишком большое или слишком маленькое.");
                Console.WriteLine("Попробуйте еще раз.");
                Console.WriteLine("----------------------");
            }
            catch (Exception)
            {
                // Любая другая ошибка
                Console.WriteLine("Произошла неизвестная ошибка.");
                Console.WriteLine("Попробуйте еще раз.");
                Console.WriteLine("----------------------");
            }
        }

        // Выводим итоговый результат
        Console.WriteLine("ИТОГОВЫЙ РЕЗУЛЬТАТ:");
        Console.WriteLine("==================");

        if (count > 0)
        {
            Console.WriteLine($"Общая сумма всех чисел: {totalSum}");
            Console.WriteLine($"Количество введенных чисел: {count}");

            // Вычисляем среднее значение
            double average = totalSum / count;
            Console.WriteLine($"Среднее значение: {average:F2}");

            // Дополнительная информация
            Console.WriteLine("----------------------");

            if (totalSum > 0)
            {
                Console.WriteLine("Сумма положительная");
            }
            else if (totalSum < 0)
            {
                Console.WriteLine("Сумма отрицательная");
            }
            else
            {
                Console.WriteLine("Сумма равна нулю");
            }
        }
        else
        {
            Console.WriteLine("Вы не ввели ни одного числа (кроме нуля).");
            Console.WriteLine("Сумма: 0");
        }

        Console.WriteLine("==================");
        Console.WriteLine("ПРОГРАММА ЗАВЕРШЕНА");
        Console.Write("Нажмите любую клавишу, чтобы выйти...");
        Console.ReadKey();
    }
}