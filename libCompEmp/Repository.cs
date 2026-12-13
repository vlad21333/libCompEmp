namespace libCompEmp;

public class Repository : IRepository
{
    private CEFactory? _factory;

    public Repository(ApplicationContext context)
    {
        ArgumentNullException.ThrowIfNull(context);
        Context = context;
    }

    public ApplicationContext Context { get; }

    public void FactoryRegistration(CEFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        _factory = factory;
    }

    public Company? AddCompany(string companyName)
        => _factory?.CreateCompany(companyName);

    public int AddCompanies(List<Company> companieslist)
    {
        ArgumentNullException.ThrowIfNull(companieslist);
        var retained = companieslist.ToHashSet();

        foreach (var company in Context.Companies)
        {
            if (!retained.Contains(company))
                DetachEmployees(company);
        }

        Context.Companies.Clear();

        foreach (var company in companieslist)
        {
            foreach (var employee in company.Employees)
                AttachEmployee(employee, company);

            Context.Companies.Add(company);
        }

        return companieslist.Count;
    }

    public Company? UpdateCompany(Company company)
    {
        ArgumentNullException.ThrowIfNull(company);
        var existing = GetCompany(company.Id);

        if (existing is not null)
            existing.Name = company.Name;

        return existing;
    }

    public void RemoveCompany(Company? company)
    {
        if (company is null || GetCompany(company.Id) is not { } existing)
            return;

        DetachEmployees(existing);
        Context.Companies.Remove(existing);
    }

    public IEnumerable<Company> GetCompanies() => Context.Companies.ToArray();

    public Company? GetCompany(int id)
        => id <= 0 ? null : Context.Companies.FirstOrDefault(company => company.Id == id);

    public Employee? AddEmployee(string employeeName, Company company)
        => _factory?.CreateEmployee(employeeName, company);

    public Employee? AddEmployee(string employeeName, int companyId)
        => _factory?.CreateEmployee(employeeName, companyId);

    public int AddEmployees(List<Employee> emplist, Company company)
    {
        ArgumentNullException.ThrowIfNull(emplist);
        ArgumentNullException.ThrowIfNull(company);
        var existing = GetCompany(company.Id);

        if (existing is null)
            return 0;

        // Сохраняем копию на случай, если передан текущий список сотрудников.
        var incoming = emplist.ToArray();
        DetachEmployees(existing);

        foreach (var employee in incoming)
        {
            if (employee.Company is { } previous && !ReferenceEquals(previous, existing))
                previous.Employees.Remove(employee);

            AttachEmployee(employee, existing);
            existing.Employees.Add(employee);
        }

        return incoming.Length;
    }

    public Employee? UpdateEmployee(Employee employee, Company company)
    {
        ArgumentNullException.ThrowIfNull(employee);
        ArgumentNullException.ThrowIfNull(company);
        var existing = GetEmployee(employee.Id, company.Id);

        if (existing is not null)
            existing.Name = employee.Name;

        return existing;
    }

    public void RemoveEmployee(Employee employee, Company company)
    {
        var existingCompany = GetCompany(company.Id);
        var existingEmployee = FindEmployee(existingCompany, employee.Id);

        if (existingCompany is null || existingEmployee is null)
            return;

        existingCompany.Employees.Remove(existingEmployee);
        existingEmployee.Company = null;
    }

    public IEnumerable<Employee> GetEmployees(Company? company)
        => company is null ? [] : GetCompany(company.Id)?.Employees.ToArray() ?? [];

    public Employee? GetEmployee(int employeeId, int companyId)
        => FindEmployee(GetCompany(companyId), employeeId);

    private static Employee? FindEmployee(Company? company, int id)
        => id <= 0 ? null : company?.Employees.FirstOrDefault(employee => employee.Id == id);

    private static void AttachEmployee(Employee employee, Company company)
    {
        employee.CompanyId = company.Id;
        employee.Company = company;
    }

    private static void DetachEmployees(Company company)
    {
        foreach (var employee in company.Employees)
            employee.Company = null;

        company.Employees.Clear();
    }
}   