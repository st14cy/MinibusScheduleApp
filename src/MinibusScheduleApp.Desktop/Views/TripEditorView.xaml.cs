using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using MinibusScheduleApp.Desktop.ViewModels;

namespace MinibusScheduleApp.Desktop.Views;

public partial class TripEditorView : UserControl
{
    public TripEditorView() => InitializeComponent();

    private void BindColumns(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (e.NewValue is not TripEditorViewModel editor)
            return;

        BindingOperations.SetBinding(PlanColumn, DataGridColumn.IsReadOnlyProperty,
            new Binding(nameof(TripEditorViewModel.IsFactMode)) { Source = editor });
        BindingOperations.SetBinding(ActualColumn, DataGridColumn.IsReadOnlyProperty,
            new Binding(nameof(TripEditorViewModel.IsPlanMode)) { Source = editor });
        BindingOperations.SetBinding(BoardedColumn, DataGridColumn.IsReadOnlyProperty,
            new Binding(nameof(TripEditorViewModel.IsPlanMode)) { Source = editor });
    }
}
