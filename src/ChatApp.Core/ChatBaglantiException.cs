namespace ChatApp.Core;

/// <summary>Bağlantı hatalarını kullanıcıya anlaşılır bir mesajla iletmek için kullanılır.</summary>
public class ChatBaglantiException : Exception
{
    public ChatBaglantiException(string message, Exception? inner = null) : base(message, inner) { }
}
