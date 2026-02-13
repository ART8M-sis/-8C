using System;

namespace Chome6
{
    internal class Program
    {
        static void Main()
        {
            Money m1 = new Money(100, 50);
            Money result = null;

            int choice= -1;
            int vr;

            Console.WriteLine($"Сума: {m1}");

            do
            {
                Console.WriteLine("\n===== МЕНЮ =====");
                Console.WriteLine("1. Додавання (+)");
                Console.WriteLine("2. Віднімання (-)");
                Console.WriteLine("3. Ділення на число (/)");
                Console.WriteLine("4. Множення на число (*)");
                Console.WriteLine("5. Інкремент (++)");
                Console.WriteLine("6. Декремент (--)");
                Console.WriteLine("7. Порівняння");
                Console.WriteLine("8. Створити нову суму");
                Console.WriteLine("9. Показати суми");
                Console.WriteLine("0. Вихід");
                Console.Write("Ваш вибір: ");

                try
                {
                    choice = int.Parse(Console.ReadLine());

                    switch (choice)
                    {
                        case 1:
                            Console.Write("Введіть кількість гривень: ");
                            int plu1 = int.Parse(Console.ReadLine());
                            Console.Write("Введіть кількість копійок: ");
                            int plu2 = int.Parse(Console.ReadLine());
                            Money mp = new Money(plu1, plu2);
                            result = m1 + mp;
                            Console.WriteLine($"{m1} + {mp} = {result}");
                            m1 = m1 + mp;
                            break;

                        case 2:
                            Console.Write("Введіть кількість гривень: ");
                            int min1 = int.Parse(Console.ReadLine());
                            Console.Write("Введіть кількість копійок: ");
                            int min2 = int.Parse(Console.ReadLine());
                            Money mm = new Money(min1, min2);
                            result = m1 - mm;
                            Console.WriteLine($"{m1} - {mm} = {result}");
                            m1 = m1 - mm;
                            break;

                        case 3:
                            Console.Write("Введіть число: ");
                            int d = int.Parse(Console.ReadLine());
                            result = m1 / d;
                            Console.WriteLine($"{m1} / {d} = {result}");
                            m1 = m1 / d;
                            break;

                        case 4:
                            Console.Write("Введіть число: ");
                            int mn = int.Parse(Console.ReadLine());
                            result = m1 * mn;
                            Console.WriteLine($"{m1} * {mn} = {result}");
                            m1 = m1 * mn;
                            break;

                        case 5:
                            Console.WriteLine($"До: {m1}");
                            m1++;
                            Console.WriteLine($"Після ++: {m1}");
                            break;

                        case 6:
                            Console.WriteLine($"До: {m1}");
                            m1--;
                            Console.WriteLine($"Після --: {m1}");
                            break;

                        case 7:
                            Console.Write("Введіть кількість гривень: ");
                            int por1 = int.Parse(Console.ReadLine());
                            Console.Write("Введіть кількість копійок: ");
                            int por2 = int.Parse(Console.ReadLine());
                            Money pp = new Money(por1, por2);
                            Console.WriteLine($"{m1} порівняно з {pp}:");
                            Console.WriteLine($"<  : {(m1 < pp ? "Так" : "Ні")}");
                            Console.WriteLine($">  : {(m1 > pp ? "Так" : "Ні")}");
                            Console.WriteLine($"== : {(m1 == pp ? "Так" : "Ні")}");
                            Console.WriteLine($"!= : {(m1 != pp ? "Так" : "Ні")}");
                            break;

                        case 8:
                            Console.Write("Гривні: ");
                            long h = long.Parse(Console.ReadLine());
                            Console.Write("Копійки: ");
                            int k = int.Parse(Console.ReadLine());

                            m1 = new Money(h, k);

                            Console.WriteLine("Сума збережена!");
                            break;

                        case 9:
                            Console.WriteLine($"Сума: {m1}");
                            break;
                    }
                }
                catch (BankruptException ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }
                catch (FormatException)
                {
                    Console.WriteLine("Помилка: введіть число!");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Помилка: {ex.Message}");
                }

            } while (choice != 0);

            Console.WriteLine("Програма завершена.");
        }
    }
}
