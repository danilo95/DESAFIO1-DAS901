using System;
using System.Windows.Forms;
using Library.App.Services;
using Library.App.Domain;

namespace Library.App
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            var svc = Seed();

            Application.Run(new MainForm(svc));
        }

        static LibraryService Seed()
        {
            var svc = new LibraryService();
            svc.Books.Add(new Book("Clean Code", 2008, 5, "Robert C. Martin", "9780132350884"));
            svc.Books.Add(new Book("Refactoring", 1999, 3, "Martin Fowler", "9780201485677"));
            svc.Users.Add(new Student("Ana"));
            svc.Users.Add(new Teacher("Carlos"));
            return svc;
        }
    }
}
