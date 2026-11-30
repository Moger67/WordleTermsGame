namespace WordleTermsGame;

/// <summary>
/// Точка входа приложения. Запускает главное окно игры.
/// </summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        // Включает современный визуальный стиль и высокое DPI (настройки заданы в .csproj).
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
