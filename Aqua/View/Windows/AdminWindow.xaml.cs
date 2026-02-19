using Aqua.AppData;
using Aqua.View.Pages;
using System.Windows;

namespace Aqua.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для AdminWindow.xaml
    /// </summary>
    public partial class AdminWindow : Window
    {
        public AdminWindow()
        {
            InitializeComponent();
            FrameHelper.selectedFrame = MainFrameAdmin;
            AdminCrudTicketPage adminCrudTicketPage = new AdminCrudTicketPage();
            MainFrameAdmin.Navigate(adminCrudTicketPage);
        }
        private void GoOutBtn_Click(object sender, RoutedEventArgs e)
        {
            AuthorisationWindow authorisationWindow = new AuthorisationWindow();
            authorisationWindow.Show();
            Close();
        }

        private void CrudTicket_Click(object sender, RoutedEventArgs e)
        {
            AdminCrudTicketPage adminCrudTicketPage = new AdminCrudTicketPage();
            MainFrameAdmin.Navigate(adminCrudTicketPage);
        }

        private void CrudUser_Click(object sender, RoutedEventArgs e)
        {
            AdminCrudUserPage adminCrudUserPage = new AdminCrudUserPage();
            MainFrameAdmin.Navigate(adminCrudUserPage);
        }
    }
}