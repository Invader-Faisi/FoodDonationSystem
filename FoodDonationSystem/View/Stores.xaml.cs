using FoodDonationSystem.View.SubView;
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

namespace FoodDonationSystem.View
{
    /// <summary>
    /// Interaction logic for Stores.xaml
    /// </summary>
    public partial class Stores : UserControl
    {
        public Stores()
        {
            InitializeComponent();
        }

        private void Add_Button_Click(object sender, RoutedEventArgs e)
        {
            var store = new AddStore();
            store.Show();
        }
    }
}
