using System.Collections.Concurrent;
using ChatApp.Core;

namespace ChatApp.Tests;

/// <summary>Olay tabanlı async kodu test etmek için yardımcılar.</summary>
internal static class Bekle
{
    public static async Task KosulAsync(Func<bool> kosul, string aciklama, int ms = 5000)
    {
        var son = DateTime.UtcNow.AddMilliseconds(ms);
        while (DateTime.UtcNow < son)
        {
            if (kosul()) return;
            await Task.Delay(20);
        }
        throw new Exception("Zaman aşımı: " + aciklama);
    }
}

/// <summary>Bir istemcinin aldığı mesajları toplar.</summary>
internal sealed class MesajToplayici
{
    public ConcurrentQueue<Mesaj> Mesajlar { get; } = new();
    public volatile IReadOnlyList<string> SonListe = Array.Empty<string>();
    public volatile string? KopmaNedeni;

    public MesajToplayici(ChatIstemci i)
    {
        i.MesajAlindi += (_, m) => Mesajlar.Enqueue(m);
        i.KullanicilarGuncellendi += (_, l) => SonListe = l;
        i.BaglantiKesildi += (_, n) => KopmaNedeni = n;
    }

    public bool Var(Func<Mesaj, bool> f) => Mesajlar.Any(f);
}
