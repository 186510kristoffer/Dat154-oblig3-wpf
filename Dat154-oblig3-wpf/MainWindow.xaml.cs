using Dat154_oblig3_wpf.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Dat154_oblig3_wpf
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly Dat154Context dataContext=new();

        private readonly LocalView<Student> Students;
        public MainWindow()
        {
            InitializeComponent();
            Students = dataContext.Students.Local;

        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            try
            {
                dataContext.Students.Load();
                studentList.DataContext = Students.OrderBy(s => s.Studentname);
            }
            catch (Exception ex)
            { 
                MessageBox.Show("Feil ved henting av studenter: " + ex.Message);
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {

        }

        private void TextBox_TextChanged(object sender, TextChangedEventArgs e)
        {

        }

        private void searchButton_Click(object sender, RoutedEventArgs e)
        {
            studentList.DataContext = Students.Where(s => s.Studentname.Contains(searchField.Text))
                .OrderBy(s => s.Studentname);
        }

        private void opg2vindu_Click(object sender, RoutedEventArgs e)
        {
            Opg2Window opg2vindu = new Opg2Window();
            opg2vindu.Show();
        }

        private void opg3vindu_Click(object sender, RoutedEventArgs e)
        {
            Opg3Window opg3vindu = new Opg3Window();
            opg3vindu.Show();
        }

        private void opg4vindu_Click(object sender, RoutedEventArgs e)
        {
            Opg4Window opg4vindu = new Opg4Window();
            opg4vindu.Show();
        }

        private void opg5vindu_Click(object sender, RoutedEventArgs e)
        {
            Opg5Window opg5vindu = new Opg5Window();
            opg5vindu.Show();
        }
    }
}