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
    /// Interaction logic for SignUp.xaml
    /// </summary>
    public partial class SignUp : Page
    {
        LibraryEntities db = new LibraryEntities();
        public SignUp()
        {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var u = db.Users.Find(usernametxt.Text , emailtxt.Text , pass.Password);
            if (u != null)
            {
                MessageBox.Show("User already exists. Please try again.");
                NavigationService.Navigate(new Login());
            }
            else
            {
                var password = pass.Password;
                var confirmPassword = confpass.Password;

                if (password != confirmPassword)
                {
                    MessageBox.Show("Passwords do not match. Please try again.");
                    return;
                }
                else
                {
                    var user = new User
                    {
                        FullName = usernametxt.Text,
                        Email = emailtxt.Text,
                        Password = password,
                        Role = member ?.IsChecked == true ? "Customer" : "Librarian"
                    };
                    db.Users.Add(user);
                    db.SaveChanges();
                    NavigationService.Navigate(new Login());

                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new Login());
        }
    }
}
