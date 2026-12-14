
lesson2.HMath _clsmatch = new lesson2.HMath();

Console.WriteLine("Сколько элементов добавить в массив?");
var count = int.Parse(Console.ReadLine()!);
Console.WriteLine($"В массиве будет ВСЕГО столько элементов: {count}");

var array = new int[count];

for (var i = 0; i < array.Length; i++)
{
    Console.WriteLine($"Введите цифру {i + 1}:");
    var elm = int.Parse(Console.ReadLine()!);
    array[i] = elm; 
}

/*Console.WriteLine("Результат факториал 5");
Console.WriteLine(_clsmatch.factorial(5));*/

Console.WriteLine("Результат для метода МАКС:");
Console.WriteLine(_clsmatch.Max(array));

Console.WriteLine("Результат для метода МИН:");
Console.WriteLine(_clsmatch.Min(array));

Console.WriteLine("Результат для метода CУММА:");
Console.WriteLine(_clsmatch.Sum(array));