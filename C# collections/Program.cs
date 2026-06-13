using System;
using System.Collections;
using System.Collections.Generic;

//t1
public static class GenericUtilities
{
    public static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
}
//t2
public class MyStack<T>
{
    private readonly List<T> items = new List<T>();

    public int Count => items.Count;

    public void Push(T item)
    {
        items.Add(item);
    }

    public T Pop()
    {
        if (Count == 0)
            throw new InvalidOperationException("Стек порожній.");

        T item = items[Count - 1];
        items.RemoveAt(Count - 1);
        return item;
    }

    public T Peek()
    {
        if (Count == 0)
            throw new InvalidOperationException("Стек порожній.");

        return items[Count - 1];
    }
}

//t3
public abstract class SeaCreature
{
    public string Name { get; set; }
    public string Species { get; set; }
    public int Age { get; set; }

    public abstract string GetInfo();
}

public class Dolphin : SeaCreature
{
    public bool CanJump { get; set; }

    public override string GetInfo()
    {
        return $"Дельфін: {Name}, Вид: {Species}, Вік: {Age} років, Може стрибати: {CanJump}";
    }
}

public class Shark : SeaCreature
{
    public double MaxDepth { get; set; }

    public override string GetInfo()
    {
        return $"Акула: {Name}, Вид: {Species}, Вік: {Age} років, Макс. глибина: {MaxDepth} м";
    }
}

public class Turtle : SeaCreature
{
    public string ShellPattern { get; set; }

    public override string GetInfo()
    {
        return $"Черепаха: {Name}, Вид: {Species}, Вік: {Age} років, Візерунок панцира: {ShellPattern}";
    }
}

public class Oceanarium : IEnumerable<SeaCreature>
{
    private readonly List<SeaCreature> creatures = new List<SeaCreature>();

    public int Count => creatures.Count;

    public void AddCreature(SeaCreature creature)
    {
        creatures.Add(creature);
    }

    public IEnumerator<SeaCreature> GetEnumerator()
    {
        return creatures.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
//t4
public class EmployeeManager
{
    private readonly Dictionary<string, string> employees =
        new Dictionary<string, string>();

    public void AddEmployee(string login, string password)
    {
        if (employees.ContainsKey(login))
            throw new ArgumentException("Такий логін вже існує.");

        employees.Add(login, password);
    }

    public void RemoveEmployee(string login)
    {
        if (!employees.ContainsKey(login))
            throw new ArgumentException("Логін не знайдено.");

        employees.Remove(login);
    }

    public void UpdateEmployee(string oldLogin, string newLogin, string newPassword)
    {
        if (!employees.ContainsKey(oldLogin))
            throw new ArgumentException("Логін не знайдено.");

        if (oldLogin != newLogin && employees.ContainsKey(newLogin))
            throw new ArgumentException("Новий логін вже існує.");

        employees.Remove(oldLogin);
        employees[newLogin] = newPassword;
    }

    public string GetPassword(string login)
    {
        if (!employees.ContainsKey(login))
            throw new ArgumentException("Логін не знайдено.");

        return employees[login];
    }

    public bool ContainsLogin(string login)
    {
        return employees.ContainsKey(login);
    }
}

//____________________________________________________
class Program
{
    static void Main()
    {
        //t1
        Console.WriteLine("=== Завдання 1: Generic Swap ===");

        int a = 5;
        int b = 10;

        Console.WriteLine($"До обміну: a = {a}, b = {b}");

        GenericUtilities.Swap(ref a, ref b);
        Console.WriteLine($"Після обміну: a = {a}, b = {b}");

        string str1 = "Hello";
        string str2 = "World";

        Console.WriteLine($"До обміну: str1 = {str1}, str2 = {str2}");

        GenericUtilities.Swap(ref str1, ref str2);

        Console.WriteLine($"Після обміну: str1 = {str1}, str2 = {str2}");

        //t2
        Console.WriteLine("\n=== Завдання 2: Generic Stack ===");

        MyStack<int> stack = new MyStack<int>();

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine($"Кількість елементів: {stack.Count}");
        Console.WriteLine($"Верхній елемент: {stack.Peek()}");
        Console.WriteLine($"Видалений елемент: {stack.Pop()}");
        Console.WriteLine($"Кількість після Pop(): {stack.Count}");

        //t3
        Console.WriteLine("\n=== Завдання 3: Океанаріум ===");

        Oceanarium oceanarium = new Oceanarium();

        oceanarium.AddCreature(new Dolphin
        {
            Name = "Боніто",
            Species = "Афаліна",
            Age = 5,
            CanJump = true
        });

        oceanarium.AddCreature(new Shark
        {
            Name = "Блискавка",
            Species = "Біла акула",
            Age = 8,
            MaxDepth = 200
        });

        oceanarium.AddCreature(new Turtle
        {
            Name = "Міранда",
            Species = "Зелена черепаха",
            Age = 12,
            ShellPattern = "Зелений"
        });

        Console.WriteLine("Мешканці океанаріуму:");

        foreach (SeaCreature creature in oceanarium)
        {
            Console.WriteLine(creature.GetInfo());
        }

        Console.WriteLine($"Всього мешканців: {oceanarium.Count}");

        //t4
        Console.WriteLine("\n=== Завдання 4: Employee Manager ===");

        EmployeeManager manager = new EmployeeManager();

        manager.AddEmployee("admin", "12345");
        manager.AddEmployee("user", "qwerty");

        Console.WriteLine($"Пароль для admin: {manager.GetPassword("admin")}");

        manager.UpdateEmployee("admin", "administrator", "newpassword");

        Console.WriteLine(
            $"Пароль для administrator: {manager.GetPassword("administrator")}"
        );

        manager.RemoveEmployee("user");

        Console.WriteLine(
            $"Логін user існує: {manager.ContainsLogin("user")}"
        );

        Console.WriteLine("\nУсі завдання виконано успішно!");
    }
}