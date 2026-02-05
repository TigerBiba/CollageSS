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
    /// Логика взаимодействия для AddEditSchedule.xaml
    /// </summary>
    public partial class AddEditSchedule : Page
    {
        private readonly Schedule _schedule;
        public AddEditSchedule(Schedule schedule = null)
        {
            InitializeComponent();
            _schedule = schedule;
            LoadPage();
        }

        public void LoadPage()
        {
            var context = CollageSSEntities.GetContext();
            cmbGroup.ItemsSource = context.StudyGroup.Select(sg => sg.Id).ToList();
            cmbDiscipline.ItemsSource = context.Disciplines.ToList().Select(d => d.Name);
            cmbTeacher.ItemsSource = context.Teachers.ToList().Select(t => t.FirstName);
            cmbClassroom.ItemsSource = context.Classrooms.Select(d => d.Id).ToList();

            if (_schedule == null)
            {
                btnAdd.Visibility = Visibility.Visible;
                return;
            }

            btnUpdate.Visibility = Visibility.Visible;

            cmbGroup.SelectedIndex = (int)_schedule.GroupId - 1;
            cmbDiscipline.SelectedIndex = (int)_schedule.DisciplineId - 1;
            cmbTeacher.SelectedIndex = (int)_schedule.TeacherId - 1;
            cmbClassroom.SelectedItem = _schedule.ClassroomId;

            tbStartDate.Text = _schedule.StartTime.ToString();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                var context = CollageSSEntities.GetContext();

                Schedule newSchedule = new Schedule();

                var date = DateTime.Parse(tbStartDate.Text);

                newSchedule.GroupId = cmbGroup.SelectedIndex + 1;
                newSchedule.DisciplineId = cmbDiscipline.SelectedIndex + 1;
                newSchedule.TeacherId = cmbTeacher.SelectedIndex + 1;
                newSchedule.ClassroomId = (long)cmbClassroom.SelectedItem;
                newSchedule.StartTime = date;
                newSchedule.EndTime = date + TimeSpan.FromMinutes(90);

                context.Schedule.Add(newSchedule);
                context.SaveChanges();

                NavigationService.Navigate(new SchedulePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неизвестная ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void btnUpdate_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                var context = CollageSSEntities.GetContext();

                var schedule = context.Schedule.First(s => s.Id == _schedule.Id);

                var date = DateTime.Parse(tbStartDate.Text);

                schedule.GroupId = cmbGroup.SelectedIndex + 1;
                schedule.DisciplineId = cmbDiscipline.SelectedIndex + 1;
                schedule.TeacherId = cmbTeacher.SelectedIndex + 1;
                schedule.ClassroomId = (long)cmbClassroom.SelectedItem;
                schedule.StartTime = date;
                schedule.EndTime = date + TimeSpan.FromMinutes(90);

                context.SaveChanges();

                NavigationService.Navigate(new SchedulePage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неизвестная ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        private bool IsValid()
        {
            var sb = new StringBuilder();

            if (cmbGroup.SelectedIndex == -1)
                sb.AppendLine("Группа должна быть указана");
            if (cmbDiscipline.SelectedIndex == -1)
                sb.AppendLine("Дисциплина должна быть указана");
            if (cmbTeacher.SelectedIndex == -1)
                sb.AppendLine("Преподаватель должен быть указан");
            if (cmbClassroom.SelectedIndex == -1)
                sb.AppendLine("Кабинет должен быть указан");
            if (!DateTime.TryParse(tbStartDate.Text, out DateTime date) || date < DateTime.UtcNow)
                sb.AppendLine("Дата и время начала должно быть указано, либо указано не в том формате или дата меньше сейчас");

            var context = CollageSSEntities.GetContext();
            var schedules = context.Schedule.ToList();

            foreach(var item in schedules)
            {
                if (_schedule == null)
                    break;

                if (item.Id == _schedule.Id)
                    continue;

                if(date > item.StartTime && date < item.EndTime)
                    sb.AppendLine("Внимание пересечение времени, выберите другое время");
            }

            if (sb.Length != 0)
            {
                MessageBox.Show($"Перед тем как продолжить решите эти проблемы: \n{sb.ToString()}", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
