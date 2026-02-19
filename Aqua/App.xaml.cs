using Aqua.Model;
using System.Windows;

namespace Aqua
{
    /// <summary>
    /// Логика взаимодействия для App.xaml
    /// </summary>
    public partial class App : Application
    {
        public static User CurrentUser { get; set; }
        private static YaroslavEntities _context;
        public static YaroslavEntities GetContext()
        {
            if (_context == null)
            {
                _context = new YaroslavEntities();
            }
            return _context;
        }
    }
}