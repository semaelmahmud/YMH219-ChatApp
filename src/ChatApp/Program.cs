using ChatApp.Forms;

namespace ChatApp;

internal static class Program
{
    /// <summary>
    /// Argümansız: başlangıç penceresi (sunucu/istemci seçimi).
    /// --sunucu : doğrudan sunucu penceresi    --istemci : doğrudan istemci penceresi
    /// Aynı uygulamanın birden fazla örneği çalıştırılarak (ör. bir sunucu + iki istemci) mesajlaşılabilir.
    /// </summary>
    [STAThread]
    private static void Main(string[] args)
    {
        ApplicationConfiguration.Initialize();
        Form ana = args.FirstOrDefault()?.ToLowerInvariant() switch
        {
            "--sunucu" => new SunucuForm(),
            "--istemci" => new IstemciForm(),
            _ => new BaslangicForm()
        };
        Application.Run(ana);
    }
}
