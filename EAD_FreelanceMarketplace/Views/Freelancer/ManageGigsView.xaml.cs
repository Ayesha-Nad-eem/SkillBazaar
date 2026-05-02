using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Freelancer
{
    public partial class ManageGigsView : UserControl
    {
        public ManageGigsView()
        {
            InitializeComponent();
            this.DataContext = new ManageGigsViewModel();
        }

        private void DataGrid_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}
