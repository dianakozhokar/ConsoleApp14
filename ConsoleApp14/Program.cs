using System;
using System.Collections.Generic;

namespace LabCollections
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = System.Text.Encoding.UTF8;

            //Завдання 1
            Console.WriteLine("Керування стеком документів\n");

            Stack<Document> documents = new Stack<Document>();

            documents.Push(new Document("Звіт про продажі", "Продажі за вересень"));
            documents.Push(new Document("Річний звіт", "Звіт за 2025 рік"));
            documents.Push(new Document("Накладна", "Документ 7639"));

            Console.WriteLine("Верхній документ: " + documents.Peek().Title);

            Console.WriteLine("Видаляємо верхній документ");
            documents.Pop();

            Console.WriteLine("Новий верхній документ: " + documents.Peek().Title);

            Console.WriteLine("\nУсі документи у стеці:");
            foreach (var doc in documents)
                Console.WriteLine(doc);

            Console.WriteLine("\nТестування завершено\n");

            //Завдання 2 
            Console.WriteLine("Керування чергою замовлень\n");

            Queue<Order> orders = new Queue<Order>();

            orders.Enqueue(new Order(1, "Шаурма"));
            orders.Enqueue(new Order(2, "Піцца"));
            orders.Enqueue(new Order(3, "Суші"));

            Console.WriteLine("Найстарше замовлення: " + orders.Peek().Dish);

            Console.WriteLine("Видаляємо перше замовлення");
            orders.Dequeue();

            Console.WriteLine(" Найстарше замовлення також: " + orders.Peek().Dish);

            Console.WriteLine("\nУсі замовлення у черзі:");
            foreach (var o in orders)
                Console.WriteLine(o);

            Console.WriteLine("\nТестування завершено\n");

            // Завдання 3
            Console.WriteLine("Магазин книг зі словником\n");

            Dictionary<int, Book> books = new Dictionary<int, Book>();

            books.Add(1, new Book(1, "Зелена миля", "Стівен Кінг"));
            books.Add(2, new Book(2, "Куджо", "Стівен Кінг"));
            books.Add(3, new Book(3, "Воно", "Стівен Кінг"));

            Console.WriteLine("Отримуємо книгу з ID 2:");
            Console.WriteLine(books[2]);

            Console.WriteLine("Видаляємо книгу з ID 1");
            books.Remove(1);

            Console.WriteLine("\nУсі книги у словнику:");
            foreach (var kv in books)
                Console.WriteLine($"ID {kv.Key}: {kv.Value}");

            Console.WriteLine("\nТестування завершено");

        }
    }

    class Document
    {
        public string Title { get; set; }
        public string Content { get; set; }

        public Document(string title, string content)
        {
            Title = title;
            Content = content;
        }

        public override string ToString() => $"Документ: {Title}, Опис: {Content}";
    }

    class Order
    {
        public int Id { get; set; }
        public string Dish { get; set; }

        public Order(int id, string dish)
        {
            Id = id;
            Dish = dish;
        }

        public override string ToString() => $"Замовлення №{Id}: {Dish}";
    }

    class Book
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Author { get; set; }

        public Book(int id, string title, string author)
        {
            Id = id;
            Title = title;
            Author = author;
        }

        public override string ToString() => $"{Title} — {Author}";
    }
}
