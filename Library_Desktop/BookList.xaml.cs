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
    /// Interaction logic for BookList.xaml
    /// </summary>
    public partial class BookList : Page
    {
        LibraryEntities db = new LibraryEntities();
        User user = new User();
        public BookList()
        {
            InitializeComponent();
        }
        public BookList(bool isAvailable, bool sort, string selectedCategory , User u)
        {
            InitializeComponent();
            user = u;
            var book = db.Books.AsQueryable();
            book = book.Where(b => b.Category == selectedCategory);

            if (isAvailable)
            {
                book = book.Where(e => e.Quantity > 0);
            }
            else
            {
                book = book.Where(b => b.Category == selectedCategory);
            }

            if (sort)
            {
                book = book.OrderBy(b => b.Title);
            }
            else
            {
                book = book.OrderByDescending(b => b.Title);
            }


            bookslist.ItemsSource = book.ToList();

        }
       


        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BookDetails(bookslist.SelectedItem as Book , user));
        }
    }
}
