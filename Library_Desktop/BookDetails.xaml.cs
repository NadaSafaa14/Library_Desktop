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
    /// Interaction logic for BookDetails.xaml
    /// </summary>
    public partial class BookDetails : Page
    {
        User user = new User();
        public BookDetails()
        {
            InitializeComponent();
        }
        public BookDetails(Book bok , User u)
        {
            InitializeComponent();
            TitleBox.Text = bok.Title;
            AuthorBox.Text = bok.Author;
            CategoryBox.Text = bok.Category;
            QuantityBox.Text = bok.Quantity.ToString();
            DescriptionBox.Text = bok.Description;
            IsbnBox.Text = bok.ISBN;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new BorrowBook(user));
        }

        private void Back_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
    }
}
