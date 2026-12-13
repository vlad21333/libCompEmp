namespace libCompEmp.Tests;

public sealed class CompanyTests : IDisposable
{
    private readonly ApplicationContext _context = new();
    private readonly Repository _repository;
    private readonly CEFactory _factory;

    public CompanyTests()
    {
        _repository = new Repository(_context);
        _factory = new CEFactory(_repository);
        _repository.FactoryRegistration(_factory);
    }

    [Fact]
    public void AddCompanyWithoutFactoryReturnsNull()
    {
        var repository = new Repository(_context);

        var company = repository.AddCompany("ТехСфера");

        Assert.Null(company);
        Assert.Empty(_context.Companies);
    }

    [Fact]
    public void AddCompanyRegistersFirstCompany()
    {
        var company = _repository.AddCompany("ТехСфера");

        Assert.NotNull(company);
        Assert.Equal(1, company.Id);
        Assert.Same(company, Assert.Single(_context.Companies));
    }

    [Fact]
    public void FactoryIncrementsCompanyIds()
    {
        var companies = new[] { "Альфа", "Бета", "Гамма" }
            .Select(_factory.CreateCompany)
            .ToArray();

        Assert.Equal(new[] { 1, 2, 3 }, companies.Select(company => company.Id));
        Assert.Equal(companies, _context.Companies.ToArray());
    }

    [Fact]
    public void GetCompaniesReturnsAllCompanies()
    {
        var first = _factory.CreateCompany("Альфа");
        var second = _factory.CreateCompany("Бета");

        var companies = _repository.GetCompanies();

        Assert.Equal(new[] { first, second }, companies);
    }

    [Fact]
    public void GetCompanyReturnsStoredInstance()
    {
        var company = _factory.CreateCompany("Альфа");

        var result = _repository.GetCompany(company.Id);

        Assert.Same(company, result);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(999)]
    public void GetCompanyReturnsNullForInvalidId(int id)
    {
        _factory.CreateCompany("Альфа");

        var result = _repository.GetCompany(id);

        Assert.Null(result);
    }

    [Fact]
    public void UpdateCompanyChangesNameAndKeepsStaff()
    {
        var original = _factory.CreateCompany("Альфа");
        var employee = _factory.CreateEmployee("Иван", original);
        var changes = new Company("Бета", original.Id);

        var result = _repository.UpdateCompany(changes);

        Assert.Same(original, result);
        Assert.Equal(changes.Id, original.Id);
        Assert.Equal("Бета", original.Name);
        Assert.Same(employee, Assert.Single(original.Employees));
    }

    [Fact]
    public void RemoveCompanyDetachesStaff()
    {
        var company = _factory.CreateCompany("Альфа");
        var employee = _factory.CreateEmployee("Иван", company)!;

        _repository.RemoveCompany(company);

        Assert.Empty(_context.Companies);
        Assert.Empty(company.Employees);
        Assert.Null(employee.Company);
        Assert.Null(_repository.GetCompany(company.Id));
    }

    [Fact]
    public void AddCompaniesReplacesAndClearsContext()
    {
        var oldCompany = _factory.CreateCompany("Альфа");
        var employee = _factory.CreateEmployee("Иван", oldCompany)!;
        var replacement = new Company("Бета", 7);

        var count = _repository.AddCompanies([replacement]);
        var stored = _repository.GetCompanies().ToArray();
        var nextId = _factory.CreateCompany("Гамма").Id;
        var emptyCount = _repository.AddCompanies([]);

        Assert.Equal(1, count);
        Assert.Same(replacement, Assert.Single(stored));
        Assert.Null(employee.Company);
        Assert.Equal(8, nextId);
        Assert.Equal(0, emptyCount);
        Assert.Empty(_context.Companies);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void CompanyRejectsBlankName(string? name)
    {
        var exception = Record.Exception(() => new Company(name!, 1));

        Assert.IsType<ArgumentException>(exception);
    }

    [Fact]
    public void CompanyOperationsRejectNullArguments()
    {
        var addError = Record.Exception(() => _repository.AddCompanies(null!));
        var updateError = Record.Exception(() => _repository.UpdateCompany(null!));

        Assert.IsType<ArgumentNullException>(addError);
        Assert.IsType<ArgumentNullException>(updateError);
    }

    public void Dispose()
    {
        _factory.Dispose();
        _context.Dispose();
    }
}