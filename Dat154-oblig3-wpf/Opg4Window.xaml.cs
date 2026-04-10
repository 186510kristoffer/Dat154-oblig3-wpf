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
    /// Interaction logic for Opg4Window.xaml
    /// </summary>
    public partial class Opg4Window : Window
    {
        private readonly Dat154Context dataContext = new();

        private readonly LocalView<Grade> Grades;
        public Opg4Window()
        {
            InitializeComponent();

            var karakterer = dataContext.Grades
                   .Include(g => g.Student)
                   .Include(g => g.CoursecodeNavigation)
                   .Where(g => g.Grade1 == "F")
                   .OrderBy(g => g.CoursecodeNavigation.Coursename)
                   .ThenBy(g => g.Student.Studentname)
                   .ToList();
            resultList.ItemsSource = karakterer;

        }
    }
}
