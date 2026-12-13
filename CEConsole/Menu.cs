using libCompEmp;
using static CEConsole.ConsoleInput;
using static CEConsole.ViewUtils;

namespace CEConsole;

internal sealed class Menu(IRepository repository)
{
    public void Run()
    {
        try
        {
            ShowMenu("Менеджмент компаний и сотрудников", "Выход",
                ("Управление компаниями", ManageCompanies),
                ("Управление сотрудниками", ManageEmployees),
                ("Просмотр данных", () => ListCompanies(includeEmployees: true)),
                ("Очистка всех данных", ClearData));
        }
        catch (EndOfStreamException)
        {
            Console.WriteLine();
        }

        PrintMessage("Работа завершена.");
    }

    private void ManageCompanies()
        => ShowMenu("Управление компаниями", "Назад",
            ("Добавить компанию", AddCompany),
            ("Показать список компаний", () => ListCompanies(includeEmployees: false)),
            ("Обновить компанию", UpdateCompany),
            ("Удалить компанию", RemoveCompany));

    private void ManageEmployees()
        => ShowMenu("Управление сотрудниками", "Назад",
            ("Добавить сотрудника", AddEmployee),
            ("Показать сотрудников", ListEmployees),
            ("Обновить сотрудника", UpdateEmployee),
            ("Удалить сотрудника", RemoveEmployee));

    private static void ShowMenu(
        string title, string backLabel, params (string Label, Action Run)[] options)
    {
        while (true)
        {
            PrintHeader(title);

            for (int index = 0; index < options.Length; index++)
                PrintMessage($"{index + 1}. {options[index].Label}");

            PrintMessage($"{options.Length + 1}. {backLabel}");

            int selection = ReadInt("Выберите пункт: ");
            if (selection == options.Length + 1)
                return;

            if (selection < 1 || selection > options.Length)
            {
                PrintError("Выберите пункт из списка.");
                continue;
            }

            options[selection - 1].Run();
            Console.WriteLine();
        }
    }

    private void AddCompany()
    {
        if (ReadName("Название компании: ") is { } name &&
            repository.AddCompany(name) is { } company)
        {
            PrintMessage($"Компания добавлена (ID: {company.Id}).");
        }
    }

    private void UpdateCompany()
    {
        if (ReadCompany() is not { } company || ReadName("Новое название: ") is not { } name)
            return;

        repository.UpdateCompany(new Company(name, company.Id));
        PrintMessage("Компания обновлена.");
    }

    private void RemoveCompany()
    {
        if (ReadCompany() is not { } company ||
            !ConfirmAction($"Удалить компанию «{company.Name}» и её сотрудников?"))
            return;

        repository.RemoveCompany(company);
        PrintMessage("Компания удалена.");
    }

    private void AddEmployee()
    {
        if (ReadCompany() is not { } company || ReadName("Имя сотрудника: ") is not { } name)
            return;

        if (repository.AddEmployee(name, company.Id) is { } employee)
            PrintMessage($"Сотрудник добавлен (ID: {employee.Id}).");
    }

    private void UpdateEmployee()
    {
        if (ReadCompany() is not { } company || ReadEmployee(company) is not { } employee ||
            ReadName("Новое имя: ") is not { } name)
            return;

        repository.UpdateEmployee(new Employee(name, employee.Id, company.Id), company);
        PrintMessage("Сотрудник обновлён.");
    }

    private void RemoveEmployee()
    {
        if (ReadCompany() is not { } company || ReadEmployee(company) is not { } employee ||
            !ConfirmAction($"Удалить сотрудника «{employee.Name}»?"))
            return;

        repository.RemoveEmployee(employee, company);
        PrintMessage("Сотрудник удалён.");
    }

    private void ListEmployees()
    {
        if (ReadCompany() is not { } company)
            return;

        PrintCompanyInfo(company);

        foreach (var employee in repository.GetEmployees(company))
            PrintEmployeeInfo(employee);
    }

    private void ListCompanies(bool includeEmployees)
    {
        PrintHeader(includeEmployees ? "Просмотр данных" : "Список компаний");

        var companies = repository.GetCompanies().ToArray();
        PrintMessage($"Всего компаний: {companies.Length}");

        foreach (var company in companies)
        {
            PrintCompanyInfo(company);

            if (includeEmployees)
            {
                foreach (var employee in repository.GetEmployees(company))
                    PrintEmployeeInfo(employee);
            }
        }
    }

    private void ClearData()
    {
        if (!ConfirmAction("Удалить все компании и всех сотрудников?"))
            return;

        repository.AddCompanies([]);
        PrintMessage("Все данные очищены.");
    }

    private Company? ReadCompany()
    {
        var company = repository.GetCompany(ReadInt("ID компании: "));

        if (company is null)
            PrintError("Компания не найдена. Укажите существующий положительный ID.");

        return company;
    }

    private Employee? ReadEmployee(Company company)
    {
        var employee = repository.GetEmployee(ReadInt("ID сотрудника: "), company.Id);

        if (employee is null)
            PrintError("Сотрудник не найден в этой компании. Проверьте ID.");

        return employee;
    }

    private static string? ReadName(string prompt)
    {
        var value = ReadString(prompt);

        if (value.Length > 0)
            return value;

        PrintError("Значение не может быть пустым.");
        return null;
    }

    private static bool ConfirmAction(string prompt)
    {
        if (Confirm(prompt))
            return true;

        PrintMessage("Действие отменено.");
        return false;
    }
}