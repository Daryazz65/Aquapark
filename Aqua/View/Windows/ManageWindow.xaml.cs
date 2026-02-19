using Aqua.AppData;
using Aqua.View.Pages;
using System.Windows;

namespace Aqua.View.Windows
{
    /// <summary>
    /// Логика взаимодействия для ManageWindow.xaml
    /// </summary>
    public partial class ManageWindow : Window
    {
        public ManageWindow()
        {
            InitializeComponent();
            FrameHelper.selectedFrame = MainFrame;
            ManageCrudClientsPage manageCrudClientsPage = new ManageCrudClientsPage();
            MainFrame.Navigate(manageCrudClientsPage);
        }

        private void ClientsBtn_Click(object sender, RoutedEventArgs e)
        {
            ManageCrudClientsPage manageCrudClientsPage = new ManageCrudClientsPage();
            MainFrame.Navigate(manageCrudClientsPage);
        }

        private void VisitBtn_Click(object sender, RoutedEventArgs e)
        {
            ManageCrudVisitPage manageCrudVisitPage = new ManageCrudVisitPage();
            MainFrame.Navigate(manageCrudVisitPage);
        }

        private void TicketBtn_Click(object sender, RoutedEventArgs e)
        {
            ManageReadOnlyTicketPage manageReadOnlyTicketPage = new ManageReadOnlyTicketPage();
            MainFrame.Navigate(manageReadOnlyTicketPage);
        }

        private void GoOutBtn_Click(object sender, RoutedEventArgs e)
        {
            AuthorisationWindow authorisationWindow = new AuthorisationWindow();
            authorisationWindow.Show();
            Close();
        }
    }
}
