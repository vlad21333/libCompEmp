namespace libCompEmp;

public class CEFactory : IDisposable
{
    private readonly Repository _repo;
    private bool _disposed;

    public CEFactory(Repository repository)
    {
        ArgumentNullException.ThrowIfNull(repository);
        _repo = repository;
    }

    public Company CreateCompany(string companyName)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        int id = NextId(_repo.Context.Companies.Select(company => company.Id));
        var company = new Company(companyName, id);
        _repo.Context.Companies.Add(company);

        return company;
    }

    public Employee? CreateEmployee(string employeeName, Company company)
        => CreateEmployee(employeeName, company?.Id ?? 0);

    public Employee? CreateEmployee(string employeeName, int companyId)
    {
        ObjectDisposedException.ThrowIf(_disposed, this);

        var company = _repo.GetCompany(companyId);
        if (company is null || string.IsNullOrWhiteSpace(employeeName))
            return null;

        int id = NextId(company.Employees.Select(employee => employee.Id));
        var employee = new Employee(employeeName, id, company);
        company.Employees.Add(employee);

        return employee;
    }

    private static int NextId(IEnumerable<int> ids)
        => checked(ids.DefaultIfEmpty(0).Max() + 1);

    public void Dispose()
    {
        _disposed = true;
        GC.SuppressFinalize(this);
    }
}