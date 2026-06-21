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
using System.Data;
using System.Data.OleDb;

namespace BulPgia
{
    /// <summary>
    /// Interaction logic for Page1.xaml
    /// </summary>
    public partial class Page1 : Page
    {
        public Page1()
        {
            InitializeComponent();
        }

        private void playerName_Click(object sender, RoutedEventArgs e)
        {
            int x1 = int.Parse(((ComboBoxItem)ColorsCombo.SelectedItem).Content.ToString());
            int x2 = int.Parse(((ComboBoxItem)MultiCombo.SelectedItem).Content.ToString());
            string x3 = (nameTExtBox.Text).Trim();


            NavigationService nav = NavigationService.GetNavigationService(this);
             nav.Navigate(new Page2(x1,x2,x3));
        }

      
    }
}
