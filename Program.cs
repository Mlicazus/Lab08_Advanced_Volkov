// // Шаг 2. CountDown и первая модификация

// void CountUp(int i, int n) // здесь я добавил i, как число, с которого мы начинаем
// {

//     if (i > n) // здесь поменял условие так, чтобы метод работал до ограничения в виде n
//     {
//         Console.WriteLine("Пуск!");
//         return;
//     }
//     Console.WriteLine(i); // вывожу на экран i вместо n
//     CountUp(i + 1, n); // теперь здесь я добавляю к i единицу, n не трогаю
// }
// CountUp(1, 5);

// // Шаг 3. Соберите SumToN с трассировкой самостоятельно

// int SumToN(int n)
// {
//     Console.WriteLine($"Вход: {n}");
//     if (n == 1)
//     {
//         return 1;
//     }
//     int result = n + SumToN(n - 1);
//     System.Console.WriteLine($"Выход: {n}, result = {result}");
//     return result;
// }
// SumToN(5);

// // Шаг 4. Глубина рекурсии

// void CountDownWithDepth(int n, int depth)
// {
//     Console.WriteLine($"{new string(' ', depth * 2)}Вызов: n={n}");
//     if (n == 0)
//         return;
//     CountDownWithDepth(n - 1, depth + 1);
// }
// CountDownWithDepth(3, 1);

// // Задача A. Сумма цифр числа

// int SumDigits(int n)
// {
//     if (n % 10 == 0)
//     {
//         return 0;
//     }
//     int result = (n % 10) + SumDigits(n / 10);
//     return result;
// }
// System.Console.WriteLine(SumDigits(4725));

// // Итоговая задача. Рекурсивный анализ числа

// int CountDigits(int n)
// {
//     if (n % 10 == 0)
//     {
//         return 0;
//     }
//     int count = 1 + CountDigits(n / 10);
//     return count;
// }
// int SumDigits(int n)
// {
//     if (n % 10 == 0)
//     {
//         return 0;
//     }
//     int result = (n % 10) + SumDigits(n / 10);
//     return result;
// }
// // int MaxDigit(int n, out int max)
// // {
// //     if (n == 0)
// //     {
// //         return 0;
// //     }
// //     int result = MaxDigit(n / 10);
// //     if ((result % 10) > max)
// //     {
// //         max = result % 10;
// //     }
// //     return max;
// // }
// // int PrintDigits(int n)
// // {
// //     if (n % 10 == 0)
// //     {
// //         return 0;
// //     }
// // }
// System.Console.Write($"Введите ваше число: ");
// int num = int.Parse(System.Console.ReadLine());
// System.Console.WriteLine($"Кол-во цифр: {CountDigits(num)}");
// System.Console.WriteLine($"Сумма цифр: {SumDigits(num)}");
// System.Console.WriteLine($"Максимальная цифра: ERROR (Reason for error: the program's author is stupid)");
// System.Console.WriteLine($"Цифры: ERROR (Reason for error: the program's author is stupid)");