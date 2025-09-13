using System;
using System.Collections.Generic;
using System.Linq;
using Library.App.Domain;
using System.ComponentModel;


namespace Library.App.Services
{
    public class LibraryService
    {
        public BindingList<Book> Books { get; } = new BindingList<Book>();
        public BindingList<Person> Users { get; } = new BindingList<Person>();
        public BindingList<Loan> Loans { get; } = new BindingList<Loan>();

        private readonly int[] _loansPerMonth = new int[12];

        public Loan CreateLoan(Guid bookId, Guid userId)
        {
            var book = Books.FirstOrDefault(b => b.Id == bookId);
            var user = Users.FirstOrDefault(u => u.Id == userId);
            if (book == null || user == null) return null;
            if (!book.TryTakeOne()) return null;
            var loan = new Loan(bookId, userId);
            Loans.Add(loan);
            _loansPerMonth[loan.LoanDate.Month - 1]++;
            return loan;
        }

        public bool ReturnLoan(Guid loanId)
        {
            var loan = Loans.FirstOrDefault(l => l.Id == loanId);
            if (loan == null || loan.IsReturned) return false;
            var book = Books.FirstOrDefault(b => b.Id == loan.BookId);
            if (book != null) book.ReturnOne();
            loan.Return();
            return true;
        }

        public List<Tuple<Book,int>> TopBorrowedBooks(int top = 10)
        {
            var counter = Loans.GroupBy(l => l.BookId).ToDictionary(g => g.Key, g => g.Count());
            return counter.OrderByDescending(kv => kv.Value)
                .Take(top)
                .Select(kv => Tuple.Create(Books.FirstOrDefault(b => b.Id == kv.Key), kv.Value))
                .Where(t => t.Item1 != null).ToList();
        }

        public List<Tuple<Person,int>> MostActiveUsers(int top = 10)
        {
            var counter = Loans.GroupBy(l => l.UserId).ToDictionary(g => g.Key, g => g.Count());
            return counter.OrderByDescending(kv => kv.Value)
                .Take(top)
                .Select(kv => Tuple.Create(Users.FirstOrDefault(u => u.Id == kv.Key), kv.Value))
                .Where(t => t.Item1 != null).ToList();
        }

        public int[] LoansPerMonth() => (int[])_loansPerMonth.Clone();
    }
}
