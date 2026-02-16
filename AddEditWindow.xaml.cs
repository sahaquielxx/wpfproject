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
using WpfApp1.Models;

namespace WpfApp1
{
    /// <summary>
    /// Логика взаимодействия для AddEditWindow.xaml
    /// </summary>
    public partial class AddEditWindow : Window
    {
        User addUser = new();
        public AddEditWindow()
        {
            InitializeComponent();
            DataContext = addUser;
        }

        private void btnAdd_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                using var db = new User03Context();

                if (!db.Users.Any(u => u.Login == addUser.Login))
                {
                    db.Users.Add(addUser);
                    db.SaveChanges();

                    MessageBox.Show("Пользователь успешно добавлен");
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Ошибка добавления пользователя");

                }
            }
            catch (Exception ex)
            { 
                MessageBox.Show(ex.Message);
            }
        }
    }
}
