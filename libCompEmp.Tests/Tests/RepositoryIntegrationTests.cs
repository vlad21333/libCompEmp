namespace libCompEmp.Tests;

public sealed class RepositoryIntegrationTests : IDisposable
{
    private readonly ApplicationContext _context = new();
    private readonly Repository _repository;
    private readonly CEFactory _factory;

    public RepositoryIntegrationTests()
    {
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
        _repository.FactoryRegistration(_factory);
    }

    [Fact]
    public void ContextFactoryAndRepositoryShareCompaniesAndStaff()
    {
        var first = _repository.AddCompany("Альфа")!;
        var second = _repository.AddCompany("Бета")!;
        var ivan = _repository.AddEmployee("Иван", first)!;
        var maria = _repository.AddEmployee("Мария", first.Id)!;
        var alex = _repository.AddEmployee("Алекс", second.Id)!;

        Assert.Equal(new[] { first, second }, _context.Companies.ToArray());
        Assert.Same(first, _repository.GetCompany(first.Id));
        Assert.Same(second, _repository.GetCompany(second.Id));
        Assert.Equal(ivan.Id, alex.Id);
        Assert.Same(ivan, _repository.GetEmployee(ivan.Id, first.Id));
        Assert.Same(maria, _repository.GetEmployee(maria.Id, first.Id));
        Assert.Same(alex, _repository.GetEmployee(alex.Id, second.Id));
        Assert.All(new[] { ivan, maria }, employee => Assert.Same(first, employee.Company));
        Assert.Same(second, alex.Company);
        Assert.Equal(new[] { ivan, maria }, _repository.GetEmployees(first));
        Assert.Same(alex, Assert.Single(_repository.GetEmployees(second)));
    }

    [Fact]
    public void RemoveCompanyCascadesOnlyInsideThatCompany()
    {
        var company = _repository.AddCompany("Альфа")!;
        var other = _repository.AddCompany("Бета")!;
        var first = _repository.AddEmployee("Иван", company)!;
        var second = _repository.AddEmployee("Мария", company)!;
        var survivor = _repository.AddEmployee("Алекс", other)!;

        _repository.RemoveCompany(company);

        Assert.Null(_repository.GetCompany(company.Id));
        Assert.Null(_repository.GetEmployee(first.Id, company.Id));
        Assert.Null(_repository.GetEmployee(second.Id, company.Id));
        Assert.Null(first.Company);
        Assert.Null(second.Company);
        Assert.Empty(company.Employees);
        Assert.Same(survivor, _repository.GetEmployee(survivor.Id, other.Id));
    }

    [Fact]
    public void DisposedFactoryRejectsCreation()
    {
        var company = _factory.CreateCompany("Альфа");
        _factory.Dispose();

        var addCompany = Record.Exception(() => _repository.AddCompany("Бета"));
        var byId = Record.Exception(() => _repository.AddEmployee("Иван", company.Id));
        var byCompany = Record.Exception(() => _repository.AddEmployee("Иван", company));

        Assert.IsType<ObjectDisposedException>(addCompany);
        Assert.IsType<ObjectDisposedException>(byId);
        Assert.IsType<ObjectDisposedException>(byCompany);
        Assert.Empty(company.Employees);
        Assert.Single(_context.Companies);
    }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}