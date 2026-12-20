# Melike’nin Sohbet Atölyesi

YMH219 Nesne Tabanlı Programlama dersi Ek Ödev 9 için C# ve Windows Forms ile geliştirilen yerel LLM sohbet uygulaması.

**Öğrenci:** Melike Gücin — 240541081

## Kullanılan teknolojiler

- C#, .NET 10 ve Windows Forms
- Ollama üzerinde `qwen3:4b-instruct-2507-q4_K_M` modeli
- `HttpClient` ile asenkron HTTP POST ve `System.Text.Json` ile JSON işlemleri

Model yerel olarak çalışır. Varsayılan sunucu `http://127.0.0.1:11434/api/chat` adresidir; API anahtarı kullanılmaz. Bu Mac/Parallels kurulumunda model Mac üzerinde çalışır. Depoya alınmayan `Chatbot/ollama.local.json` dosyası, uygulamayı yalnızca Parallels özel ağındaki `http://10.211.55.2:11434/api/chat` adresine bağlar. Ayar dosyası derlemede uygulamanın yanına kopyalanır; başka bilgisayarda dosya yoksa varsayılan localhost kullanılır.

## Çalıştırma

1. Windows bilgisayara [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) ve [Ollama](https://ollama.com/download/windows) kur.
2. Windows terminalinde modeli indir:

   ```powershell
   ollama pull qwen3:4b-instruct-2507-q4_K_M
   ```

3. Ollama uygulamasını açık tut. Sunucu çalışmıyorsa ayrı terminalde `ollama serve` komutunu çalıştır ve pencereyi açık bırak. Bu bilgisayardaki taşınabilir kurulumda `C:\Ollama\Ollama-Baslat.cmd` de kullanılabilir.
4. Visual Studio’da `YMH219-Chatbot.slnx` çözümünü aç; .NET masaüstü geliştirme iş yükünün kurulu olduğundan emin ol.
5. **Build → Rebuild Solution**, ardından **Start** ile çalıştır. Terminalden de derlenebilir:

   ```powershell
   dotnet build Chatbot/Chatbot.csproj -c Release
   ```

6. Mesaj yazıp **Gönder** düğmesine bas veya **Ctrl+Enter** kullan. İlk istekte model belleğe yüklenirken bekleme süresi uzayabilir.

Bu Mac/Parallels kurulumunda Windows açıkken Masaüstü → `Ollama_Kurulum_Dosyalari` → `Ollama-Mac-Baslat.command` dosyasını açmak Mac sunucusunu başlatır. Sunucu şu anda arka planda çalışır. Model dosyaları iCloud Masaüstü dışında `~/.ollama/models-ymh219` içinde tutulur. Diğer Windows bilgisayarlarda yukarıdaki standart Ollama kurulumu ve localhost adresi kullanılabilir.

İsteğe bağlı yerel ayar biçimi (bu dosya `.gitignore` ile dışlanır):

```json
{"apiUrl":"http://10.211.55.2:11434/api/chat"}
```

Arayüz `Form1.cs` içinde oluşturulur; tasarım ekranında boş form görünmesi çalışma hatası değildir. Proje .NET 10 kullandığı için ayrıca `System.Text.Json` NuGet paketi eklemek gerekmez.

## Özellikler ve yapı

- `ChatServisi.cs`: Yerel model bağlantısı, JSON yanıtının okunması, sistem talimatı ve konuşma geçmişi. Doğrudan yanıt üreten Instruct modeli kullanılır.
- `ChatMesaji.cs`: `role` ve `content` alanlarının modeli.
- `Form1.cs`: Mesaj girişi, sohbet görünümü, bekleme durumu ve hata bildirimleri.
- Başarılı konuşmanın son 12 soru-cevap çifti bir sonraki isteğe eklenir.
- **Yeni Sohbet**, önceki konuşmayı bellekten ve ekrandan temizler.
- İstek sırasında düğmeler devre dışı kalır; pencere kapanınca bekleyen istek iptal edilir.
- Boş mesaj, eksik model, bağlantı sorunu, süre aşımı ve geçersiz yanıt kullanıcıya açıklanır.

## Sınırlar

- Bir dil modeli yanlış veya tutarsız cevap üretebilir; cevaplar doğrulanmalıdır. İsimler için hazır cevap veya regex kullanılmaz; yanıtı gerçek yerel model üretir.
- En fazla 2000 karakterlik mesaj kabul edilir; model bağlamı 4096 token ile sınırlıdır. Uzun konuşmalarda eski bilgiler unutulabilir.
- Konuşmalar yalnızca bellekte tutulur; uygulama kapanınca kaybolur.
- Modelin ilk indirmesi internet gerektirir. Model indirildikten sonra yerel sohbet için internet gerekmez.
- Hız ve kullanılabilir model boyutu bilgisayarın belleğine ve işlemcisine bağlıdır.

## Doğrulama

- Windows üzerinde .NET 10 uygulama derlemesi: 0 hata, 0 uyarı.
- Servis üzerinden gerçek modelle altı mesaj: Melike ile tanışma, adını hatırlama, Ankara yanıtı, geçmişi temizledikten sonra eski adı kullanmama, Ece ile tanışma ve Ece’yi hatırlama kontrolleri geçti.
- Kullanıcının adını botun kendi adı gibi söyleyen ilk yanıt biçimi de kontrol edildi.
- Ayar dosyası yokken localhost kullanımı ve bozuk ayarda HTTP isteğinden önce açıklayıcı hata verilmesi kontrol edildi.
- Bunlar servis ve derleme kontrolleridir; başka bilgisayar denemesi ve arayüz ekran görüntüleri henüz tamamlanmadı.

## Eksik teslim kanıtları

- Çalışan uygulamadan en az iki gerçek ekran görüntüsünü depoya ekle ve bu README içinde göster.
- Başka bir Windows bilgisayarda çalıştırmayı dene ve gerçek sonucu kaydet.
- Classroom’a [GitHub profil bağlantısını](https://github.com/melikegcncodes) ekle.
