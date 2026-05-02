using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Freelancer
{
    public partial class CreateGigView : UserControl
    {
        public CreateGigView()
        {
            InitializeComponent();
            this.DataContext = new CreateGigViewModel();
        }
    }
}
