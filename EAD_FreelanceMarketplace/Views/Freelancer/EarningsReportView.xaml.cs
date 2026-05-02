using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Freelancer
{
    public partial class EarningsReportView : UserControl
    {
        public EarningsReportView()
        {
            InitializeComponent();
            this.DataContext = new EarningsReportViewModel();
        }
    }
}
