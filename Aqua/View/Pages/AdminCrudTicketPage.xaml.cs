using System;
using System.Data.Entity;
using System.Windows;
using System.Windows.Controls;

namespace Aqua.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminCrudTicketPage.xaml
    /// </summary>
    public partial class AdminCrudTicketPage : Page
    {
        private Model.YaroslavEntities _context;

        public AdminCrudTicketPage()
        {
            InitializeComponent();
            Loaded += AdminCrudTicketPage_Loaded;
            Unloaded += AdminCrudTicketPage_Unloaded;
        }

        private void AdminCrudTicketPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void AdminCrudTicketPage_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }

        private void RefreshData()
        {
            try
            {
                _context?.Dispose();
                _context = new Model.YaroslavEntities();
                _context.Tickets.Load();
                TicketsDataGrid.ItemsSource = _context.Tickets.Local;
            }
            catch (Exception ex)
            {
                AppData.MessageBoxHelper.Error(ex);
            }
        }

        private void SaveBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                TicketsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
                TicketsDataGrid.CommitEdit();

                _context.SaveChanges();
                RefreshData();
                AppData.MessageBoxHelper.Information("Изменения сохранены");
            }
            catch (Exception ex)
            {
                AppData.MessageBoxHelper.Error(ex);
            }
        }

        private void DeleteBtn_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var selected = TicketsDataGrid.SelectedItem as Model.Ticket;
                if (selected == null)
                {
                    AppData.MessageBoxHelper.Warning("Выберите запись для удаления");
                    return;
                }

                if (!AppData.MessageBoxHelper.Question("Удалить выбранный билет?")) return;

                var toDelete = _context.Tickets.Find(selected.Id);
                if (toDelete != null)
                {
                    _context.Tickets.Remove(toDelete);
                    _context.SaveChanges();
                    RefreshData();
                }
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
