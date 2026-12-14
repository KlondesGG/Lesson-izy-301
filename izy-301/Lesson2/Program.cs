using Lesson2;
//Console.WriteLine("Hello, Russia !");


Console.WriteLine("Заполните длинну массива (введите целое число):");

int count;

while (!int.TryParse(Console.ReadLine(), out count) || count <= 0)
{
    Console.Write("Ошибка! Введите корректное целое число больше нуля: ");
}

// Создаем массив
var array = new int[count];

// Заполняем массив
for (int elm = 0; elm < count; elm++)
{
    Console.Write($"Заполните число {elm} = ");

    // Безопасное считывание числа
    while (!int.TryParse(Console.ReadLine(), out array[elm]))
    {
        Console.Write($"Ошибка! Введите целое число для элемента {elm}: ");
    }
}


HMath _clsmath = new HMath();

// Выводим результаты
Console.WriteLine("---------------------------------");
Console.Write("Введите число для вычисления факториала: ");
int num = Convert.ToInt32(Console.ReadLine());
Console.WriteLine($"Факториал {num} равен: {_clsmath.Factorial(num)}");
Console.WriteLine($"Сумма равна: {_clsmath.Sum(array)}");
Console.WriteLine($"Максимальное число: {_clsmath.Max(array)}");
Console.WriteLine($"Минимальное число: {_clsmath.Min(array)}");

Console.ReadKey();