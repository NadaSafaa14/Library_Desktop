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
    /// Interaction logic for BookFilteration.xaml
    /// </summary>
    public partial class BookFilteration : Page
    {
        LibraryEntities db = new LibraryEntities();
        User user = new User();
        public BookFilteration()
        {
            InitializeComponent();
            category.ItemsSource = db.Books.Select(c => c.Category).Distinct().ToList();
        }
        public BookFilteration(User u)
        {
            InitializeComponent();
            category.ItemsSource = db.Books.Select(c => c.Category).Distinct().ToList();
            user = u;
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            bool isAvailable = available.IsChecked == true? true:false;

            bool sortt=true;
            if(A_Z.IsChecked == true)
            {
                sortt = true;
            }
            else if (Z_A.IsChecked == true)
            {
                sortt = false;
            }
           
            string selectedCategory = category.SelectedItem as string;

            NavigationService.Navigate(new BookList(isAvailable, sortt, selectedCategory , user));


        }
    }
}
