using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using MinibusScheduleApp.Desktop.Infrastructure;

namespace MinibusScheduleApp.Desktop.ViewModels;

public abstract class DataViewModel : INotifyPropertyChanged
{
    private bool isBusy;
    private string status = "";

    public event PropertyChangedEventHandler? PropertyChanged;
    public bool CanEdit => !isBusy;
    public bool HasStatus => status.Length > 0;
    public string Status
    {
        get => status;
        protected set
        {
            if (status == value)
                return;
            Set(ref status, value);
            Notify(nameof(HasStatus));
        }
    }

    protected void Set<T>(ref T field, T value, [CallerMemberName] string? property = null)
    {
        if (EqualityComparer<T>.Default.Equals(field, value))
            return;

        field = value;
        Notify(property);
    }

    protected void Notify(string? property) =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property));

    protected async Task ReadAsync(Func<Task> query)
    {
        if (isBusy)
            return;

        isBusy = true;
        Notify(nameof(CanEdit));
        Status = "Загрузка…";
        try
        {
            await query();
        }
        catch (ArgumentException exception)
        {
            Status = exception.Message;
        }
        catch (Exception exception)
        {
            Trace.TraceError("Ошибка операции с PostgreSQL ({0}).", exception.GetType().Name);
            Status = DatabaseError.Message(exception);
        }
        finally
        {
            isBusy = false;
            Notify(nameof(CanEdit));
        }
    }
}
