using Assissment_Ahmed_ghalaab.Models;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Assissment_Ahmed_ghalaab
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public Connectionstring context = new Connectionstring();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e)
        {
            string username = txtusername.Text;
            string password = txtpassword.Text;
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter the username or password");
            }
            var user = context.Users.FirstOrDefault(u => u.UserName == username && u.UserPassword == password);
            if (user != null)
            {
                if (user.UserRole == "Manager")
                {
                    Manager manager = new Manager();
                    manager.Show();
                    this.Close();
                }
                else if (user.UserRole == "Employee")
                {
                    Employee employee = new Employee(user.UserID);
                    employee.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Wrong User Role !!!");
                }
            }
            else
            {
                MessageBox.Show($"Please enter username and password !!" ,"Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
    }
}