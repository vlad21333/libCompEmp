namespace libCompEmp.Tests;

public sealed class EmployeeTests : IDisposable
{
    private readonly ApplicationContext _context = new();
    private readonly Repository _repository;
    private readonly CEFactory _factory;

    public EmployeeTests()
    {
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
        _repository.FactoryRegistration(_factory);
    }

    [Fact]
    public void AddEmployeeWithoutFactoryReturnsNull()
    {
        var repository = new Repository(_context);
        var company = _factory.CreateCompany("Альфа");

        var byCompany = repository.AddEmployee("Иван", company);
        var byId = repository.AddEmployee("Иван", company.Id);

        Assert.Null(byCompany);
        Assert.Null(byId);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployeeByCompanyLinksItToStoredCompany()
    {
        var company = _factory.CreateCompany("Альфа");

        var employee = _repository.AddEmployee("Иван", company);

        Assert.NotNull(employee);
        Assert.Same(company, employee.Company);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployeeByCompanyIdLinksItToCompany()
    {
        var company = _factory.CreateCompany("Альфа");

        var employee = _repository.AddEmployee("Иван", company.Id);

        Assert.NotNull(employee);
        Assert.Same(company, employee.Company);
        Assert.Equal(company.Id, employee.CompanyId);
        Assert.Same(employee, Assert.Single(company.Employees));
    }

    [Fact]
    public void AddEmployeeIncrementsIdsWithinCompany()
    {
        var company = _factory.CreateCompany("Альфа");

        var first = _repository.AddEmployee("Иван", company)!;
        var second = _repository.AddEmployee("Мария", company)!;

        Assert.Equal(1, first.Id);
        Assert.Equal(2, second.Id);
    }

    [Fact]
    public void GetEmployeesReturnsStaffAndHandlesNull()
    {
        var company = _factory.CreateCompany("Альфа");
        var first = _factory.CreateEmployee("Иван", company)!;
        var second = _factory.CreateEmployee("Мария", company)!;

        var employees = _repository.GetEmployees(company);
        var missingCompany = _repository.GetEmployees(null);

        Assert.Equal(new[] { first, second }, employees);
        Assert.Empty(missingCompany);
    }

    [Fact]
    public void GetEmployeeFindsTheStoredEmployee()
    {
        var company = _factory.CreateCompany("Альфа");
        var employee = _factory.CreateEmployee("Иван", company)!;

        var result = _repository.GetEmployee(employee.Id, company.Id);

        Assert.Same(employee, result);
    }

    [Theory]
    [InlineData(0, 1)]
    [InlineData(1, 0)]
    [InlineData(-1, -1)]
    [InlineData(2, 1)]
    [InlineData(1, 2)]
    public void GetEmployeeReturnsNullForInvalidIds(int employeeId, int companyId)
    {
        var company = _factory.CreateCompany("Альфа");
        _factory.CreateEmployee("Иван", company);

        var result = _repository.GetEmployee(employeeId, companyId);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateEmployeeChangesNameAndPreservesIdentity()
    {
        var company = _factory.CreateCompany("Альфа");
        var employee = _factory.CreateEmployee("Иван", company)!;
        var changes = new Employee("Мария", employee.Id, company.Id);

        var result = _repository.UpdateEmployee(changes, company);

        Assert.Same(employee, result);
        Assert.Equal(changes.Id, employee.Id);
        Assert.Equal("Мария", employee.Name);
        Assert.Same(company, employee.Company);
    }

    [Fact]
    public void RemoveEmployeeDetachesStaffMemberAndCanBeRepeated()
    {
        var company = _factory.CreateCompany("Альфа");
        var employee = _factory.CreateEmployee("Иван", company)!;

        _repository.RemoveEmployee(employee, company);
        _repository.RemoveEmployee(employee, company);

        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(_repository.GetEmployee(employee.Id, company.Id));
    }

    [Fact]
    public void AddEmployeesReplacesStaffAndSupportsPassingSameList()
    {
        var company = _factory.CreateCompany("Альфа");
        var old = _factory.CreateEmployee("Иван", company)!;
        var replacement = new Employee("Мария", 10, 0);

        int count = _repository.AddEmployees([replacement], company);
        int sameListCount = _repository.AddEmployees(company.Employees, company);
        var stored = company.Employees.ToArray();
        var linkedCompany = replacement.Company;
        int emptyCount = _repository.AddEmployees([], company);

        Assert.Equal(1, count);
        Assert.Equal(1, sameListCount);
        Assert.Same(replacement, Assert.Single(stored));
        Assert.Same(company, linkedCompany);
        Assert.Equal(company.Id, replacement.CompanyId);
        Assert.Null(old.Company);
        Assert.Equal(0, emptyCount);
        Assert.Null(replacement.Company);
        Assert.Empty(company.Employees);
    }

    [Fact]
    public void AddEmployeeReturnsNullForMissingCompanyOrBlankName()
    {
        var company = _factory.CreateCompany("Альфа");

        var byId = _repository.AddEmployee("Иван", 99);
        var byCompany = _repository.AddEmployee("Иван", new Company("Бета", 99));
        var blankName = _repository.AddEmployee(" ", company);

        Assert.Null(byId);
        Assert.Null(byCompany);
        Assert.Null(blankName);
        Assert.Empty(company.Employees);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void EmployeeRejectsBlankName(string? name)
    {
        var company = _factory.CreateCompany("Альфа");

        var byId = Record.Exception(() => new Employee(name!, 1, company.Id));
        var byCompany = Record.Exception(() => new Employee(name!, 1, company));

        Assert.IsType<ArgumentException>(byId);
        Assert.IsType<ArgumentException>(byCompany);
    }

    [Fact]
    public void EmployeeOperationsRejectNullArguments()
    {
        var company = _factory.CreateCompany("Альфа");

        var missingList = Record.Exception(() => _repository.AddEmployees(null!, company));
        var missingCompany = Record.Exception(() => _repository.AddEmployees([], null!));
        var missingEmployee = Record.Exception(() => _repository.UpdateEmployee(null!, company));

        Assert.IsType<ArgumentNullException>(missingList);
        Assert.IsType<ArgumentNullException>(missingCompany);
        Assert.IsType<ArgumentNullException>(missingEmployee);
    }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}