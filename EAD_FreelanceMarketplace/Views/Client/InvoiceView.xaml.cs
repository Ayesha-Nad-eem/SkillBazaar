using System.Windows.Controls;
using System.Windows;
using EAD_FreelanceMarketplace.Models;
using EAD_FreelanceMarketplace.ViewModels;

namespace EAD_FreelanceMarketplace.Views.Client
{
    public partial class InvoiceView : UserControl
    {
        public InvoiceView(Order order)
        {
            InitializeComponent();
            this.DataContext = new InvoiceViewModel(order);
        }

        private void SavePdf_Click(object sender, RoutedEventArgs e)
        {
            PrintDialog printDialog = new PrintDialog();
            if (printDialog.ShowDialog() == true)
            {
                // Hide the print button temporarily
                var button = sender as Button;
                if (button != null) button.Visibility = Visibility.Collapsed;

                // Print the entire visual of the invoice
                printDialog.PrintVisual(this, "Invoice");

                if (button != null) button.Visibility = Visibility.Visible;
                
                MessageBox.Show("Invoice saved/printed successfully!", "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}
