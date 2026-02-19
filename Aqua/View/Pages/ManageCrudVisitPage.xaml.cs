using System;
using System.Data.Entity;
using System.Windows;
using System.Windows.Controls;

namespace Aqua.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для ManageCrudVisitPage.xaml
    /// </summary>
    public partial class ManageCrudVisitPage : Page
    {
        private Model.YaroslavEntities _context;

        public ManageCrudVisitPage()
        {
            InitializeComponent();
            Loaded += ManageCrudVisitPage_Loaded;
            Unloaded += ManageCrudVisitPage_Unloaded;
        }

        private void ManageCrudVisitPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void ManageCrudVisitPage_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }

        private void RefreshData()
        {
            try
            {
                _context?.Dispose();
                _context = new Model.YaroslavEntities();
                _context.Clients.Load();
                _context.Tickets.Load();
                _context.Visits.Load();
                ClientColumn.ItemsSource = _context.Clients.Local;
                TicketColumn.ItemsSource = _context.Tickets.Local;
                VisitsDataGrid.ItemsSource = _context.Visits.Local;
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
                VisitsDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
                var list = VisitsDataGrid.ItemsSource as System.Collections.IEnumerable;
                if (list == null) return;

                foreach (var obj in list)
                {
                    if (obj is Model.Visit visit)
                    {
                        if (visit.Id == 0)
                            _context.Visits.Add(visit);
                        else
                            _context.Entry(visit).State = System.Data.Entity.EntityState.Modified;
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
                var selected = VisitsDataGrid.SelectedItem as Model.Visit;
                if (selected == null)
                {
                    AppData.MessageBoxHelper.Warning("Выберите запись для удаления");
                    return;
                }

                if (!AppData.MessageBoxHelper.Question("Удалить выбранную запись?")) return;

                var toDelete = _context.Visits.Find(selected.Id);
                if (toDelete != null)
                {
                    _context.Visits.Remove(toDelete);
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
