# Melike’nin Sohbet Atölyesi

YMH219 Nesne Tabanlı Programlama dersi Ek Ödev 9 için C# ve Windows Forms ile geliştirilen yerel LLM sohbet uygulaması.

**Öğrenci:** Melike Gücin — 240541081

## Kullanılan teknolojiler

- C#, .NET 10 ve Windows Forms
- Ollama üzerinde `qwen3:1.7b` modeli
- `HttpClient` ile asenkron HTTP POST ve `System.Text.Json` ile JSON işlemleri

Model yerel olarak çalışır. Varsayılan sunucu `http://127.0.0.1:11434/api/chat` adresidir; API anahtarı kullanılmaz. Bu Mac/Parallels kurulumunda model Mac üzerinde çalışır. Depoya alınmayan `Chatbot/ollama.local.json` dosyası, uygulamayı yalnızca Parallels özel ağındaki `http://10.211.55.2:11434/api/chat` adresine bağlar. Ayar dosyası derlemede uygulamanın yanına kopyalanır; başka bilgisayarda dosya yoksa varsayılan localhost kullanılır.

## Çalıştırma

1. Windows bilgisayara [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) ve [Ollama](https://ollama.com/download/windows) kur.
2. Windows terminalinde modeli indir:

   ```powershell
   ollama pull qwen3:1.7b
   ```

3. Ollama uygulamasını açık tut. Sunucu çalışmıyorsa ayrı terminalde `ollama serve` komutunu çalıştır ve pencereyi açık bırak. Bu bilgisayardaki taşınabilir kurulumda `C:\Ollama\Ollama-Baslat.cmd` de kullanılabilir.
4. Visual Studio’da `YMH219-Chatbot.slnx` çözümünü aç; .NET masaüstü geliştirme iş yükünün kurulu olduğundan emin ol.
5. **Build → Rebuild Solution**, ardından **Start** ile çalıştır. Terminalden de derlenebilir:

   ```powershell
   dotnet build Chatbot/Chatbot.csproj -c Release
   ```

6. Mesaj yazıp **Gönder** düğmesine bas veya **Ctrl+Enter** kullan. İlk istekte model belleğe yüklenirken bekleme süresi uzayabilir.

Arayüz `Form1.cs` içinde oluşturulur; tasarım ekranında boş form görünmesi çalışma hatası değildir. Proje .NET 10 kullandığı için ayrıca `System.Text.Json` NuGet paketi eklemek gerekmez.

## Özellikler ve yapı

- `ChatServisi.cs`: Yerel model bağlantısı, JSON yanıtının okunması, sistem talimatı ve konuşma geçmişi. Modelin düşünme modu açıktır; ekranda yalnızca son yanıt gösterilir.
- `ChatMesaji.cs`: `role` ve `content` alanlarının modeli.
- `Form1.cs`: Mesaj girişi, sohbet görünümü, bekleme durumu ve hata bildirimleri.
- Başarılı konuşmanın son 12 soru-cevap çifti bir sonraki isteğe eklenir.
- **Yeni Sohbet**, önceki konuşmayı bellekten ve ekrandan temizler.
- İstek sırasında düğmeler devre dışı kalır; pencere kapanınca bekleyen istek iptal edilir.
- Boş mesaj, eksik model, bağlantı sorunu, süre aşımı ve geçersiz yanıt kullanıcıya açıklanır.

## Sınırlar

- Küçük modelin Türkçe isim ve kişi zamirlerinde tutarsız yanıtları gözlendi; bu kalite sorunu tamamen giderilmiş değildir. Bir dil modeli yanlış veya tutarsız cevap üretebilir; cevaplar doğrulanmalıdır. Kullanıcının adı gibi bilgiler için ayrıca hazırlanmış sabit cevaplar kullanılmaz.
- En fazla 2000 karakterlik mesaj kabul edilir; model bağlamı 4096 token ile sınırlıdır. Uzun konuşmalarda eski bilgiler unutulabilir.
- Konuşmalar yalnızca bellekte tutulur; uygulama kapanınca kaybolur.
- Modelin ilk indirmesi internet gerektirir. Model indirildikten sonra yerel sohbet için internet gerekmez.
- Hız ve kullanılabilir model boyutu bilgisayarın belleğine ve işlemcisine bağlıdır.

## Teslim öncesi kalan kanıtlar

- Çalışan uygulamadan en az iki gerçek ekran görüntüsünü depoya ekle ve bu README içinde göster.
- Başka bir Windows bilgisayarda çalıştırmayı dene ve gerçek sonucu kaydet.
- Classroom’a [GitHub profil bağlantısını](https://github.com/melikegcncodes) ekle.
