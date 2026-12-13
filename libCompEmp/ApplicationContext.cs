using System.Collections.ObjectModel;

namespace libCompEmp;

public class ApplicationContext : IDisposable
{
    public ApplicationContext()
    {
        Companies = new ObservableCollection<Company>();
    }

    public ObservableCollection<Company> Companies { get; }

    public void Dispose() => GC.SuppressFinalize(this);
}