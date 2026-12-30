using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace MinibusScheduleApp.Desktop.Views;

public partial class TableSearch : UserControl
{
    public TableSearch() => InitializeComponent();

    private void Submit(object sender, RoutedEventArgs e) =>
        Query.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();

    private void SubmitOnEnter(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter)
            return;

        Query.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        e.Handled = true;
    }
}
