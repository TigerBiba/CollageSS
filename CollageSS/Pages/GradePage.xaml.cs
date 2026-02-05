using CollageSS.Model;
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

namespace CollageSS.Pages
{
    /// <summary>
    /// Логика взаимодействия для GradePage.xaml
    /// </summary>
    public partial class GradePage : Page
    {
        public GradePage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void LoadPage()
        {
            var context = CollageSSEntities.GetContext();

            var library = context.Grade.ToList();

            LViewGrade.ItemsSource = library;
        }
    }
}
