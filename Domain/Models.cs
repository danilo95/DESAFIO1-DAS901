using System;
using System.Collections.Generic;

namespace Library.App.Domain
{
    public abstract class Entity
    {
        public Guid Id { get; private set; } = Guid.NewGuid();
    }

    public abstract class LibraryItem : Entity
    {
        private string _title = "";
        public string Title
        {
            get => _title;
            set => _title = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Título requerido") : value.Trim();
        }

        public int Year { get; set; }
        public int Stock { get; private set; }

        protected LibraryItem(string title, int year, int stock)
        {
            Title = title; Year = year; Stock = stock;
        }

        public void AddStock(int amount)
        {
            if (Stock + amount < 0) throw new ArgumentException("Stock inválido");
            Stock += amount;
        }

        public bool TryTakeOne()
        {
            if (Stock <= 0) return false;
            Stock--;
            return true;
        }

        public void ReturnOne() => Stock++;
    }

    public class Book : LibraryItem
    {
        public string Author { get; set; }
        public string Isbn { get; set; }

        public Book(string title, int year, int stock, string author, string isbn)
            : base(title, year, stock)
        { Author = author; Isbn = isbn; }

        public override string ToString() => $"{Title} ({Author}) - Stock:{Stock}";
    }

    public abstract class Person : Entity
    {
        private string _name = "";
        public string Name
        {
            get => _name;
            set => _name = string.IsNullOrWhiteSpace(value) ? throw new ArgumentException("Nombre requerido") : value.Trim();
        }

        protected Person(string name) { Name = name; }
        public abstract int MaxLoanDays { get; }
        public override string ToString() => Name;
    }

    public class Student : Person
    {
        public Student(string name) : base(name) { }
        public override int MaxLoanDays => 7;
    }

    public class Teacher : Person
    {
        public Teacher(string name) : base(name) { }
        public override int MaxLoanDays => 14;
    }

    public class Loan : Entity
    {
        public Guid BookId { get; }
        public Guid UserId { get; }
        public DateTime LoanDate { get; }
        public DateTime? ReturnDate { get; private set; }
        public bool IsReturned => ReturnDate.HasValue;

        public Loan(Guid bookId, Guid userId)
        {
            BookId = bookId;
            UserId = userId;
            LoanDate = DateTime.Now;
        }

        public void Return()
        {
            if (!IsReturned) ReturnDate = DateTime.Now;
        }
    }
}
