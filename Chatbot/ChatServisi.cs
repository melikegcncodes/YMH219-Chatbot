using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Chatbot
{
    public sealed class SohbetHatasi : Exception
    {
        public SohbetHatasi(string mesaj, Exception? neden = null) : base(mesaj, neden) { }
    }

    public sealed class ChatServisi : IDisposable
    {
        public const string ModelAdi = "qwen3:4b-instruct-2507-q4_K_M";
        public const string ModelGorunenAdi = "Qwen3 4B Instruct";
        private const string SistemTalimati =
            "You are an AI assistant. Answer the user in Turkish. You and the user are different people. " +
            "Personal facts stated by the user belong to the user. Address the user as sen or siz; " +
            "for their name, use the Turkish phrase 'Adın ...' or 'Adınız ...'. " +
            "When users introduce themselves, greet them by their name. " +
            "Never speak as if you were the user. For example, if the user asks what their own name is, " +
            "answer with THEIR name, using the second person. Keep answers brief. " +
            "If a personal fact has not been shared in the conversation, say you do not know it.";
        private const int EnFazlaGecmisMesaji = 24;
        private readonly List<ChatMesaji> gecmis = new List<ChatMesaji>();
        private readonly SemaphoreSlim sira = new SemaphoreSlim(1, 1);
        private readonly HttpClient istemci;

        public ChatServisi() : this(new HttpClient(new HttpClientHandler { UseProxy = false })
        {
            Timeout = TimeSpan.FromMinutes(3)
        }) { }

        internal ChatServisi(HttpClient istemci)
        {
            this.istemci = istemci ?? throw new ArgumentNullException(nameof(istemci));
        }

        public async Task<string> MesajGonderAsync(string metin, CancellationToken iptal)
        {
            metin = (metin ?? "").Trim();
            if (metin.Length == 0)
                throw new SohbetHatasi("Lütfen bir mesaj yaz.");
            if (metin.Length > 2000)
                throw new SohbetHatasi("Mesaj çok uzun. En fazla 2000 karakter yazabilirsin.");

            await sira.WaitAsync(iptal).ConfigureAwait(false);
            try
            {
                // Sunucuya yalnızca son mesajı değil, önceki konuşmayı da gönder.
                var mesajlar = new List<ChatMesaji>
                {
                    new ChatMesaji("system", SistemTalimati)
                };
                mesajlar.AddRange(gecmis);
                mesajlar.Add(new ChatMesaji("user", metin));
                string json = JsonSerializer.Serialize(new
                {
                    model = ModelAdi,
                    messages = mesajlar,
                    stream = false,
                    think = false,
                    options = new { num_ctx = 4096, num_predict = 512, temperature = 0.2 }
                });
                using (var govde = new StringContent(json, Encoding.UTF8, "application/json"))
                using (HttpResponseMessage cevap = await istemci.PostAsync(
                    ApiAdresiOku(), govde, iptal).ConfigureAwait(false))
                {
                    if (cevap.StatusCode == HttpStatusCode.NotFound)
                        throw new SohbetHatasi("Model bulunamadı. Ollama'da " + ModelAdi + " modelini indirdiğinden emin ol.");
                    if (!cevap.IsSuccessStatusCode)
                        throw new SohbetHatasi("Model yanıt veremedi. Ollama penceresini ve kullanılabilir belleği kontrol et.");
                    string yanitJson = await cevap.Content.ReadAsStringAsync().ConfigureAwait(false);
                    iptal.ThrowIfCancellationRequested();
                    using (JsonDocument belge = JsonDocument.Parse(yanitJson))
                    {
                        JsonElement mesaj, icerik;
                        if (belge.RootElement.ValueKind != JsonValueKind.Object
                            || !belge.RootElement.TryGetProperty("message", out mesaj)
                            || mesaj.ValueKind != JsonValueKind.Object
                            || !mesaj.TryGetProperty("content", out icerik)
                            || icerik.ValueKind != JsonValueKind.String)
                            throw new SohbetHatasi("Modelden geçerli bir yanıt alınamadı. Yeniden dene.");
                        string? hamYanit = icerik.GetString();
                        if (string.IsNullOrWhiteSpace(hamYanit))
                            throw new SohbetHatasi("Modelden boş bir yanıt alındı. Yeniden dene.");
                        string yanit = hamYanit.Trim();
                        // Başarısız istek, konuşma geçmişini değiştirmez.
                        gecmis.Add(new ChatMesaji("user", metin));
                        gecmis.Add(new ChatMesaji("assistant", yanit));
                        if (gecmis.Count > EnFazlaGecmisMesaji)
                            gecmis.RemoveRange(0, gecmis.Count - EnFazlaGecmisMesaji);
                        return yanit;
                    }
                }
            }
            catch (OperationCanceledException hata)
            {
                if (iptal.IsCancellationRequested) throw;
                throw new SohbetHatasi("Yanıt bekleme süresi doldu. İlk çalıştırma yavaş olabilir; yeniden dene.", hata);
            }
            catch (HttpRequestException hata)
            {
                throw new SohbetHatasi("Ollama'ya ulaşılamadı. Model sunucusunu başlatıp yeniden dene.", hata);
            }
            catch (JsonException hata)
            {
                throw new SohbetHatasi("Ollama'dan okunabilir bir JSON yanıtı alınamadı.", hata);
            }
            finally
            {
                sira.Release();
            }
        }

        private static Uri ApiAdresiOku()
        {
            string ayarDosyasi = Path.Combine(AppContext.BaseDirectory, "ollama.local.json");
            if (!File.Exists(ayarDosyasi))
                return new Uri("http://127.0.0.1:11434/api/chat");
            try
            {
                using (JsonDocument belge = JsonDocument.Parse(File.ReadAllText(ayarDosyasi)))
                {
                    if (belge.RootElement.ValueKind == JsonValueKind.Object
                        && belge.RootElement.TryGetProperty("apiUrl", out JsonElement alan)
                        && alan.ValueKind == JsonValueKind.String
                        && Uri.TryCreate(alan.GetString(), UriKind.Absolute, out Uri? adres)
                        && (adres.Scheme == Uri.UriSchemeHttp || adres.Scheme == Uri.UriSchemeHttps))
                        return adres;
                }
            }
            catch (Exception hata) when (hata is JsonException || hata is IOException || hata is UnauthorizedAccessException)
            {
                throw new SohbetHatasi("ollama.local.json ayar dosyası okunamadı. API adresini kontrol et.", hata);
            }
            throw new SohbetHatasi("ollama.local.json içinde geçerli bir HTTP veya HTTPS apiUrl adresi olmalı.");
        }

        public bool GecmisiTemizle()
        {
            if (!sira.Wait(0)) return false;
            try { gecmis.Clear(); return true; }
            finally { sira.Release(); }
        }

        public void Dispose()
        {
            istemci.Dispose();
        }
    }
}
