using Lab4.Tasks.Task1;
using Lab4.Tasks.Task2;
using Lab4.Tasks.Task5;

Console.OutputEncoding = System.Text.Encoding.UTF8;

Console.WriteLine("Лабораторна робота №4");
Console.WriteLine("Поведінкові шаблони: завдання 1, 2, 5");
Console.WriteLine();

Console.WriteLine("Завдання 1. Ланцюжок відповідальностей");
SupportMenu supportMenu = new();
supportMenu.Start();

Console.WriteLine();
Console.WriteLine("Завдання 2. Посередник");
AirTrafficControlDemo.Run();

Console.WriteLine();
Console.WriteLine("Завдання 5. Мементо");
TextEditorDemo.Run();
