using ChatApp.Core;

namespace ChatApp.Forms;

/// <summary>Formlar arasında ortak arayüz yardımcıları.</summary>
internal static class UiYardimci
{
    /// <summary>Arka plan iş parçacığından gelen olayı güvenle UI iş parçacığında çalıştırır.</summary>
    public static void UIdaCalistir(this Control c, Action a)
    {
        if (c.IsDisposed || c.Disposing) return;
        try
        {
            if (c.InvokeRequired) c.BeginInvoke(a);
            else a();
        }
        catch (InvalidOperationException) { /* form kapanıyor */ }
    }

    /// <summary>Mesajı türüne göre renklendirerek RichTextBox'a ekler.</summary>
    public static void MesajEkle(RichTextBox rtb, Mesaj m, string? benimAdim = null)
    {
        Color renk = m.Tur switch
        {
            MesajTuru.Sistem => Color.Gray,
            MesajTuru.Ozel => Color.DarkMagenta,
            _ when m.Gonderen == "Sunucu" => Color.DarkOrange,
            _ when benimAdim != null && m.Gonderen == benimAdim => Color.FromArgb(0, 90, 180),
            _ => Color.Black
        };
        rtb.SelectionStart = rtb.TextLength;
        rtb.SelectionLength = 0;
        rtb.SelectionColor = renk;
        rtb.AppendText(m.Goruntule() + Environment.NewLine);
        rtb.SelectionColor = rtb.ForeColor;
        rtb.ScrollToCaret();
    }
}
