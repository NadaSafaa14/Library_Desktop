using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Library_Desktop
{
    /// <summary>
    /// Interaction logic for LibrarianAdminPanel.xaml
    /// </summary>
    public partial class LibrarianAdminPanel : Page
    {
        LibraryEntities db = new LibraryEntities();
        public LibrarianAdminPanel()
        {
            InitializeComponent();
            BooksDataGrid.ItemsSource = db.Books.ToList();
        }

        private void BooksDataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (BooksDataGrid.SelectedItem is Book b)
            {
                TitleBox.Text = b.Title;
                AuthorBox.Text = b.Author;
                CategoryBox.Text = b.Category;
                QuantityBox.Text = b.Quantity.ToString();
                ISBNBox.Text = b.ISBN;
            }
        }

        private void Add_Click(object sender, RoutedEventArgs e)
        {
            Book newBook = new Book
            {
                Title = TitleBox.Text,
                Author = AuthorBox.Text,
                Category = CategoryBox.Text,
                Quantity = int.Parse(QuantityBox.Text),
                ISBN = ISBNBox.Text
            };
            db.Books.Add(newBook);
            db.SaveChanges();
            BooksDataGrid.ItemsSource = db.Books.ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var book = db.Books.FirstOrDefault(b => b.ISBN == ISBNBox.Text); 
            if (book != null)
            {
                book.Title = TitleBox.Text;
                book.Author = AuthorBox.Text;
                book.Category = CategoryBox.Text;
                book.Quantity = int.Parse(QuantityBox.Text);
                db.SaveChanges();
                BooksDataGrid.ItemsSource = db.Books.ToList();
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var book = db.Books.FirstOrDefault(b => b.ISBN == ISBNBox.Text);
            db.Books.Remove(book);
            db.SaveChanges();
            BooksDataGrid.ItemsSource = db.Books.ToList();
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            var book = db.Books.FirstOrDefault(b => b.ISBN == ISBNBox.Text);
            if (book != null)
            {
                TitleBox.Text = book.Title;
                AuthorBox.Text = book.Author;
                CategoryBox.Text = book.Category;
                QuantityBox.Text = book.Quantity.ToString();
                ISBNBox.Text = book.ISBN;
            }
            db.SaveChanges();
            BooksDataGrid.ItemsSource = db.Books.ToList();
            
        }
    }
}
