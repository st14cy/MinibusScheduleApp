using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Runtime.CompilerServices;
using MinibusScheduleApp.Desktop.Infrastructure;
using MinibusScheduleApp.Desktop.Services;

namespace MinibusScheduleApp.Desktop.ViewModels;

public abstract class DataViewModel(FileLogger logger) : INotifyPropertyChanged
{
    private bool isBusy;
    private string status = "";
    protected FileLogger Logger { get; } = logger;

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

    protected async Task ReadAsync(Func<Task> query, [CallerMemberName] string operation = "")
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
        catch (ValidationException exception)
        {
            Status = exception.Message;
        }
        catch (Exception exception)
        {
            Logger.LogError($"{GetType().Name}.{operation}", exception);
            Status = DatabaseError.Message(exception);
        }
        finally
        {
            isBusy = false;
            Notify(nameof(CanEdit));
        }
    }
}
