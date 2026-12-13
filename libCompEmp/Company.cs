namespace libCompEmp;

public class Company
{
    private string _name;

    public Company(string name, int id)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Имя или название не может быть пустым.", nameof(name));
        _name = name;
        Id = id;
    }

    public int Id { get; private set; }
    public List<Employee> Employees { get; set; } = [];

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
