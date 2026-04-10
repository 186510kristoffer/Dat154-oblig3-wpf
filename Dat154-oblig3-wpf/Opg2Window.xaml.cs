using Dat154_oblig3_wpf.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Dat154_oblig3_wpf
{
    /// <summary>
    /// Interaction logic for Window1.xaml
    /// </summary>
    public partial class Opg2Window : Window
    {
        private readonly Dat154Context dataContext = new();

        private readonly LocalView<Course> Courses;
        public Opg2Window()
        {
            InitializeComponent();
            Courses = dataContext.Courses.Local;
            dataContext.Courses.Load();
            courseComboBox.ItemsSource = Courses.OrderBy(c => c.Coursename);
        }
        public void courseComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if(courseComboBox.SelectedItem is Course valgtEmne)
            {
                var karakterer = dataContext.Grades
               .Include(g => g.Student)
               .Where(g => g.Coursecode == valgtEmne.Coursecode)
               .OrderBy(g=>g.Grade1)
               .ThenBy(g=>g.Student.Studentname)
               .ToList();
                courseGradeList.ItemsSource = karakterer;
            }
           
        }
    }
    
}
