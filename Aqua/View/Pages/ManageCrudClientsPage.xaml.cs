using System;
using System.Data.Entity;
using System.Windows;
using System.Windows.Controls;

namespace Aqua.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для ManageCrudClientsPage.xaml
    /// </summary>
    public partial class ManageCrudClientsPage : Page
    {
        private Model.YaroslavEntities _context;

        public ManageCrudClientsPage()
        {
            InitializeComponent();
            Loaded += ManageCrudClientsPage_Loaded;
            Unloaded += ManageCrudClientsPage_Unloaded;
        }

        private void ManageCrudClientsPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void ManageCrudClientsPage_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }

        private void RefreshData()
        {
            try
            {
                _context?.Dispose();
                _context = new Model.YaroslavEntities();
                _context.Genders.Load();
                _context.Clients.Load();
                GenderColumn.ItemsSource = _context.Genders.Local;
                ClientsDataGrid.ItemsSource = _context.Clients.Local;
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
                ClientsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
                var list = ClientsDataGrid.ItemsSource as System.Collections.IEnumerable;
                if (list == null) return;

                foreach (var obj in list)
                {
                    if (obj is Model.Client client)
                    {
                        if (client.Id == 0)
                            _context.Clients.Add(client);
                        else
                            _context.Entry(client).State = System.Data.Entity.EntityState.Modified;
                    }
                }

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
                var selected = ClientsDataGrid.SelectedItem as Model.Client;
                if (selected == null)
                {
                    AppData.MessageBoxHelper.Warning("Выберите запись для удаления");
                    return;
                }

                if (!AppData.MessageBoxHelper.Question("Удалить выбранного клиента?")) return;

                var toDelete = _context.Clients.Find(selected.Id);
                if (toDelete != null)
                {
                    _context.Clients.Remove(toDelete);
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
