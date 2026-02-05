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
    /// Логика взаимодействия для SchedulePage.xaml
    /// </summary>
    public partial class SchedulePage : Page
    {
        public SchedulePage()
        {
            InitializeComponent();
            LoadPage();
        }

        private void btnAddSchedule_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddEditSchedule());
        }

        private void LViewStudents_MouseDoubleClick(object sender, MouseButtonEventArgs e)
        {
            NavigationService.Navigate(new AddEditSchedule(LViewSchedule.SelectedItem as Schedule));
        }

        private void LoadPage()
        {
            var context = CollageSSEntities.GetContext();

            var schedule = context.Schedule.ToList();

            LViewSchedule.ItemsSource = schedule;
        }
    }
}
