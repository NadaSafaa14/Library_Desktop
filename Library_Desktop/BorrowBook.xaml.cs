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
    /// Interaction logic for BorrowBook.xaml
    /// </summary>
    
    public partial class BorrowBook : Page
    {
        LibraryEntities db = new LibraryEntities();
        User user = new User();
        public BorrowBook()
        {
            InitializeComponent();
        }
        public BorrowBook(User u)
        {
            user = u;
            InitializeComponent();
            
            BorrowedList.ItemsSource = db.BorrowRecords.Where(b => b.UserId == user.Id && b.Status == "Borrowed").Select(b => new
            {
                BookTitle = b.Book.Title,
                BorrowDate = b.BorrowDate,
                ReturnDate = b.ReturnDate
            }).ToList();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (BorrowedList.SelectedItem is BorrowRecord record)
            {
                record.Status = "Returned";
                record.ReturnDate = DateTime.Now;
                record.Book.Quantity++;

                db.SaveChanges();

                BorrowedList.Items.Refresh();
            }
        }
    }
}
