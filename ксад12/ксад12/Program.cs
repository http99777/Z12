using System;
using System.Collections.Generic;

public class MyVector<T>
{
    protected List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public bool Remove(T item)
    {
        return items.Remove(item);
    }

    public int Size()
    {
        return items.Count;
    }

    public bool IsEmpty()
    {
        return items.Count == 0;
    }

    public T[] ToArray()
    {
        return items.ToArray();
    }

    public bool Contains(T item)
    {
        return items.Contains(item);
    }
}

// Класс MyStack, унаследованный от MyVector
public class MyStack<T> : MyVector<T>
{
    // 1. Помещение элемента на вершину стека
    public void Push(T item)
    {
        items.Add(item);
    }

    // 2. Извлечение верхнего элемента из стека
    public T Pop()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст");

        // Берем последний элемент и удаляем его
        T item = items[items.Count - 1];
        items.RemoveAt(items.Count - 1);
        return item;
    }

    // 3. Возвращение верхнего элемента стека без его извлечения
    public T Peek()
    {
        if (IsEmpty())
            throw new InvalidOperationException("Стек пуст");

        return items[items.Count - 1];
    }

    // 4. Проверка, является ли стек пустым
    public bool Empty()
    {
        return IsEmpty();
    }

    // 5. Поиск «глубины» объекта в стеке
    public int Search(T item)
    {
        // Вершины стека с конца списка
        for (int i = items.Count - 1, depth = 1; i >= 0; i--, depth++)
        {
            if (EqualityComparer<T>.Default.Equals(items[i], item))
                return depth;
        }
        return -1;
    }
}

class Program
{
    static void Main()
    {
        MyStack<int> stack = new MyStack<int>();

        Console.WriteLine($"Стек пуст? {stack.Empty()}"); 

        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        Console.WriteLine($"Верхний элемент: {stack.Peek()}"); 
        Console.WriteLine($"Глубина элемента 20: {stack.Search(20)}"); 
        Console.WriteLine($"Глубина элемента 40: {stack.Search(40)}"); 

        Console.WriteLine($"Извлечение: {stack.Pop()}");
        Console.WriteLine($"Извлечение: {stack.Pop()}"); 
        Console.WriteLine($"Извлечение: {stack.Pop()}"); 

        Console.WriteLine($"Стек пуст? {stack.Empty()}"); 
    }
}
