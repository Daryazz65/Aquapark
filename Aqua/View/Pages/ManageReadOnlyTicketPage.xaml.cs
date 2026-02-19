using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Aqua.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для ManageReadOnlyTicketPage.xaml
    /// </summary>
    public partial class ManageReadOnlyTicketPage : Page
    {
        private Model.YaroslavEntities _context;

        public ManageReadOnlyTicketPage()
        {
            InitializeComponent();
            Loaded += ManageReadOnlyTicketPage_Loaded;
            Unloaded += ManageReadOnlyTicketPage_Unloaded;
        }

        private void ManageReadOnlyTicketPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void ManageReadOnlyTicketPage_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }

        private void RefreshData()
        {
            try
            {
                _context?.Dispose();
                _context = new Model.YaroslavEntities();
                TicketsDataGrid.ItemsSource = _context.Tickets.ToList();
            }
            catch (Exception ex)
            {
                AppData.MessageBoxHelper.Error(ex);
            }
        }

        private void RefreshBtn_Click(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }
    }
}
