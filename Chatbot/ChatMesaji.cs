using System.Text.Json.Serialization;

namespace Chatbot
{
    public sealed class ChatMesaji
    {
        [JsonPropertyName("role")]
        public string Rol { get; private set; }

        [JsonPropertyName("content")]
        public string Icerik { get; private set; }

        public ChatMesaji(string rol, string icerik)
        {
            Rol = rol;
            Icerik = icerik;
        }
    }
}
