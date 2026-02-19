using System;
using System.Data.Entity;
using System.Windows;
using System.Windows.Controls;

namespace Aqua.View.Pages
{
    /// <summary>
    /// Логика взаимодействия для AdminCrudUserPage.xaml
    /// </summary>
    public partial class AdminCrudUserPage : Page
    {
        private Model.YaroslavEntities _context;

        public AdminCrudUserPage()
        {
            InitializeComponent();
            Loaded += AdminCrudUserPage_Loaded;
            Unloaded += AdminCrudUserPage_Unloaded;
        }

        private void AdminCrudUserPage_Loaded(object sender, RoutedEventArgs e)
        {
            RefreshData();
        }

        private void AdminCrudUserPage_Unloaded(object sender, RoutedEventArgs e)
        {
            _context?.Dispose();
        }

        private void RefreshData()
        {
            try
            {
                _context?.Dispose();
                _context = new Model.YaroslavEntities();
                _context.Roles.Load();
                _context.Users.Load();
                RoleColumn.ItemsSource = _context.Roles.Local;
                UsersDataGrid.ItemsSource = _context.Users.Local;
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
                UsersDataGrid.CommitEdit(DataGridEditingUnit.Row, true);
                var list = UsersDataGrid.ItemsSource as System.Collections.IEnumerable;
                if (list == null) return;
                foreach (var obj in list)
                {
                    if (obj is Model.User user)
                    {
                        if (user.Id == 0)
                            _context.Users.Add(user);
                        else
                            _context.Entry(user).State = System.Data.Entity.EntityState.Modified;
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
                var selected = UsersDataGrid.SelectedItem as Model.User;
                if (selected == null)
                {
                    AppData.MessageBoxHelper.Warning("Выберите запись для удаления");
                    return;
                }

                if (!AppData.MessageBoxHelper.Question("Удалить выбранного пользователя?")) return;

                var toDelete = _context.Users.Find(selected.Id);
                if (toDelete != null)
                {
                    _context.Users.Remove(toDelete);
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
