using libCompEmp;
using ApplicationContext = libCompEmp.ApplicationContext;

namespace CEConsole;

internal sealed class AppContextInitializer : IDisposable
{
    private readonly ApplicationContext _context = new();
    private readonly CEFactory _factory;

    public AppContextInitializer()
    {
        var repository = new Repository(_context);
        _factory = new CEFactory(repository);
        repository.FactoryRegistration(_factory);
        Repository = repository;
    }

    public IRepository Repository { get; }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}