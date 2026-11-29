namespace ChatApp.Core;

/// <summary>Sunucu tarafında bağlı bir istemcinin temel bilgileri.</summary>
public sealed class BagliIstemci
{
    internal MesajKanali Kanal { get; }
    public Guid Id { get; } = Guid.NewGuid();
    public string KullaniciAdi { get; internal set; } = "";
    public string UzakAdres { get; }
    public DateTime BaglanmaZamani { get; } = DateTime.Now;
    public int MesajSayisi { get; internal set; }

    internal BagliIstemci(MesajKanali kanal)
    {
        Kanal = kanal;
        UzakAdres = kanal.UzakAdres;
    }

    public override string ToString() => $"{KullaniciAdi} ({UzakAdres})";
}
