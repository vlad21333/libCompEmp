namespace CEConsole;

internal static class ConsoleInput
{
    public static int ReadInt(string prompt)
    {
        while (true)
        {
            if (int.TryParse(ReadString(prompt), out int number))
                return number;

            ViewUtils.PrintError("Введите целое число.");
        }
    }

    public static string ReadString(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine()?.Trim() ?? throw new EndOfStreamException();
    }

    public static bool Confirm(string prompt = "Подтвердите действие")
    {
        while (true)
        {
            switch (ReadString($"{prompt} (да/нет): ").ToLowerInvariant())
            {
                case "y" or "yes" or "да" or "д":
                    return true;

                case "n" or "no" or "нет" or "н":
                    return false;

                default:
                    ViewUtils.PrintError("Введите «да» или «нет».");
                    break;
            }
        }
    }
}