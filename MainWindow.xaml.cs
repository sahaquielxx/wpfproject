using Microsoft.EntityFrameworkCore.Diagnostics;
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
using WpfApp1.Models;

namespace WpfApp1;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    private readonly User03Context _context = new User03Context();

    public MainWindow()
    {
        InitializeComponent();
        LoadData();
    }
    private void LoadData()
    {
        var users = _context.Users.ToList();
        UsersDataGrid.ItemsSource = users;
    }
}