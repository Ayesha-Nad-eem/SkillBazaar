using System.Windows;
using System.Windows.Controls;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Admin
{
    public partial class AdminSalesReportView : UserControl
    {
        public AdminSalesReportView()
        {
            InitializeComponent();
            this.DataContext = new AdminSalesReportViewModel();
        }

        private void PrintReport_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                // Hide the print button temporarily
                PrintButton.Visibility = Visibility.Collapsed;

                // Print the entire PrintableArea stackpanel
                printDialog.PrintVisual(PrintableArea, "Admin Analytics Report");

                // Restore the button
                PrintButton.Visibility = Visibility.Visible;
                
                MessageBox.Show("Analytics report saved/printed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
