using Dat154_oblig3_wpf.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace Dat154_oblig3_wpf
{
    public partial class Opg5Window : Window
    {
        private readonly Dat154Context dataContext = new();

        public Opg5Window()
        {
            InitializeComponent();

            courseComboBox.ItemsSource = dataContext.Courses.OrderBy(c => c.Coursename).ToList();
            studentComboBox.ItemsSource = dataContext.Students.OrderBy(s => s.Studentname).ToList();
            gradeComboBox.ItemsSource = new List<string> { "A", "B", "C", "D", "E", "F" };
        }

        private void courseComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            OppdaterTabell(); 
        }

        private void OppdaterTabell()
        {
            if (courseComboBox.SelectedItem is Course valgtKurs)
            {
                currentStudentsList.ItemsSource = dataContext.Grades
                    .Include(g => g.Student)
                    .Where(g => g.Coursecode == valgtKurs.Coursecode)
                    .OrderBy(g => g.Student.Studentname)
                    .ToList();
            }
        }
        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (courseComboBox.SelectedItem is Course valgtKurs &&
                studentComboBox.SelectedItem is Student valgtStudent &&
                gradeComboBox.SelectedItem is string valgtKarakter)
            {
                bool finnesAllerede = dataContext.Grades.Any(g => g.Coursecode == valgtKurs.Coursecode && g.Studentid == valgtStudent.Id);
                if (finnesAllerede)
                {
                    MessageBox.Show("Studenten er allerede i dette kurset");
                    return;
                }

 
                Grade nyKarakter = new Grade
                {
                    Coursecode = valgtKurs.Coursecode,
                    Studentid = valgtStudent.Id,
                    Grade1 = valgtKarakter
                };

                dataContext.Grades.Add(nyKarakter);
                dataContext.SaveChanges();

                OppdaterTabell();
                MessageBox.Show("Student lagt til");
            }
            else
            {
                MessageBox.Show("Velg kurs, student og karakter");
            }
        }

        private void btnRemove_Click(object sender, RoutedEventArgs e)
        {
            if (currentStudentsList.SelectedItem is Grade valgtRad)
            {
                dataContext.Grades.Remove(valgtRad);
                dataContext.SaveChanges();

                OppdaterTabell();
            }
            else
            {
                MessageBox.Show("Klikk på en student i listen til høyre før du trykker fjern.");
            }
        }
    }
}