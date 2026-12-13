namespace libCompEmp;

public class Employee
{
    private string _name;

    public Employee(string name, int id, int companyId)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя сотрудника не может быть пустым.", nameof(name));

        _name = name;
        Id = id;
        CompanyId = companyId;
    }

    public Employee(string name, int id, Company company)
        : this(name, id, (company ?? throw new ArgumentNullException(nameof(company))).Id)
    {
        Company = company;
    }

    public int Id { get; private set; }
    public int CompanyId { get; set; }
    public Company? Company { get; set; }

    public string Name
    {
        get => _name;
        set
        {
            ArgumentException.ThrowIfNullOrWhiteSpace(value);
            _name = value;
        }
    }
}