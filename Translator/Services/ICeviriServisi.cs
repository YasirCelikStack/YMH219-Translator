using Translator.Models;

namespace Translator.Services
{
    /// <summary>
    /// Çeviri yapan her servisin uyması gereken sözleşme.
    /// Form sadece bu arayüzü bilir; MyMemory yerine başka bir API'ye geçmek için
    /// yeni bir sınıf yazmak yeterli olur, formu değiştirmek gerekmez.
    /// </summary>
    public interface ICeviriServisi
    {
        /// <summary>Arayüzde ve README'de görünen servis adı.</summary>
        string Ad { get; }

        /// <summary>
        /// Metni çevirir. Başarısız olursa <see cref="CeviriException"/> fırlatır;
        /// kullanıcı iptal ederse <see cref="OperationCanceledException"/>.
        /// </summary>
        Task<CeviriSonucu> CevirAsync(string metin, string kaynakDil, string hedefDil,
                                      CancellationToken iptal = default);
    }
}
