using CollageSS.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    /// Логика взаимодействия для AddEditStudentPage.xaml
    /// </summary>
    public partial class AddEditStudentPage : Page
    {
        private readonly Students _student;
        public AddEditStudentPage(Students student = null)
        {
            InitializeComponent();
            _student = student;
            LoadPage();
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (!IsValid())
                return;

            try
            {
                var context = CollageSSEntities.GetContext();

                Students newStudent = new Students();

                newStudent.FirstName = tbFirstName.Text;
                newStudent.LastName = tbLasttName.Text;
                newStudent.MiddleName = tbMiddleName.Text;
                newStudent.BirthDate = (DateTime)dpBirthDate.SelectedDate;
                newStudent.EducationFormId = cmbStudyForm.SelectedIndex + 1;

                context.Students.Add(newStudent);
                context.SaveChanges();

                GroupStudents group = new GroupStudents();
                group.GroupId = (long)cmbGroup.SelectedItem;
                group.StudentId = context.Students.First(x => x.FirstName == tbFirstName.Text).Id;

                context.GroupStudents.Add(group);
                context.SaveChanges();

                NavigationService.Navigate(new StudentsPage());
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

                var student = context.Students.First(s => s.Id == _student.Id);
                student.FirstName = tbFirstName.Text;
                student.LastName = tbLasttName.Text;
                student.MiddleName = tbMiddleName.Text;
                student.BirthDate = (DateTime)dpBirthDate.SelectedDate;
                student.EducationFormId = cmbStudyForm.SelectedIndex + 1;

                context.SaveChanges();

                GroupStudents group = context.GroupStudents.First(gs => gs.StudentId == _student.Id);

                MovementsLog mvLog = new MovementsLog();
                mvLog.StudentId = _student.Id;
                mvLog.OldGroup = group.GroupId;
                mvLog.NewGroup = (long)cmbGroup.SelectedItem;
                context.MovementsLog.Add(mvLog);
                context.SaveChanges();

                group.GroupId = (long)cmbGroup.SelectedItem;
                group.StudentId = context.Students.First(x => x.FirstName == tbFirstName.Text).Id;
                context.SaveChanges();

                NavigationService.Navigate(new StudentsPage());
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Неизвестная ошибка: {ex}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void LoadPage()
        {
            var context = CollageSSEntities.GetContext();
            cmbGroup.ItemsSource = context.StudyGroup.Select(sg => sg.Id).ToList();

            if (_student == null)
            {
                btnAdd.Visibility = Visibility.Visible;
                return;
            }

            btnUpdate.Visibility = Visibility.Visible;

            tbFirstName.Text = _student.FirstName;
            tbLasttName.Text = _student.LastName;
            tbMiddleName.Text = _student.MiddleName;
            dpBirthDate.Text = _student.BirthDate.ToString();
            cmbStudyForm.SelectedIndex = (int)_student.EducationFormId - 1;

            cmbGroup.SelectedItem = context.GroupStudents
                .First(gs => gs.StudentId == _student.Id)
                .GroupId;
        }

        private bool IsValid()
        {
            var sb = new StringBuilder();

            if (string.IsNullOrEmpty(tbFirstName.Text))
                sb.Append("Фамилия должна быть указана");
            if (string.IsNullOrEmpty(tbLasttName.Text))
                sb.Append("Имя должно быть указано");
            if (string.IsNullOrEmpty(dpBirthDate.Text))
                sb.AppendLine("Дата рождения должна быть указана");
            if (DateTime.Parse(dpBirthDate.Text) > DateTime.Now)
                sb.AppendLine("Дата рождения не может быть больше сегодня");
            if (cmbStudyForm.SelectedIndex == -1)
                sb.AppendLine("Форма обучения должна быть указана");
            if (cmbGroup.SelectedIndex == -1)
                sb.AppendLine("Группа должна быть указана");

            if (sb.Length != 0)
            {
                MessageBox.Show($"Перед тем как продолжить решите эти проблемы: \n{sb.ToString()}", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
                return false;
            }

            return true;
        }
    }
}
