using System.Text;

namespace practice
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;
            int[] array1 = { 3, 7, 2, 9, 5, 7, 5 };
            int evenCount = 0;
            int oddCount = 0;
            int uniqueCount = 0;

            for (int i = 0; i < array1.Length; i++)
            {
                bool isUnique = true;
                for (int j = 0; j < i; j++)
                {
                    if (array1[i] == array1[j])
                    {
                        isUnique = false;
                        break;
                    }
                }
                if (isUnique) uniqueCount++;

                if (array1[i] % 2 == 0) evenCount++;
                else oddCount++;
            }
            Console.WriteLine("Завдання 1:");
            Console.WriteLine("Парні елементи: " + evenCount);
            Console.WriteLine("Непарні елементи: " + oddCount);
            Console.WriteLine("Унікальні елементи: " + uniqueCount);

            int number = int.Parse(Console.ReadLine());
            int lessCount = 0;

            for (int i = 0; i < array1.Length; i++)
            {
                if (array1[i] < number) lessCount++;
            }
            Console.WriteLine($"Кількість цифр меньших за {number}: {lessCount}");
        }
    }
}
