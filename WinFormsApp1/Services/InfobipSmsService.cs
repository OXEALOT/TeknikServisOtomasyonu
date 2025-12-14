using System;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace WinFormsApp1.Services
{
    public class InfobipSmsService
    {
        private readonly string _apiKey;
        private readonly string _baseUrl;
        private readonly string _senderName;
        private readonly HttpClient _httpClient;

        public InfobipSmsService()
        {
            // Infobip API ayarlarý - Kendi bilgilerinizi girin
            _apiKey = "5eeb5f296d6001fa806d719b139a8f94-e584dcd1-e7a7-4cdc-847f-6aa980a0584f"; // Infobip API Key
            _baseUrl = "gr69zw.api.infobip.com"; // veya size atanan base URL (ör: xxxxx.api.infobip.com)
            _senderName = "TeknikServis"; // Gönderici adý (Infobip'te kayýtlý olmalý)
            
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Add("Authorization", $"App {_apiKey}");
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
        }

        /// <summary>
        /// Tek bir numaraya SMS gönderir
        /// </summary>
        public async Task<SmsResult> SendSmsAsync(string phoneNumber, string message)
        {
            try
            {
                // Telefon numarasýný formatla (Türkiye için)
                var formattedNumber = FormatPhoneNumber(phoneNumber);

                var requestBody = new
                {
                    messages = new[]
                    {
                        new
                        {
                            destinations = new[] { new { to = formattedNumber } },
                            from = _senderName,
                            text = message
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/sms/2/text/advanced", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return new SmsResult
                    {
                        Success = true,
                        Message = "SMS baþarýyla gönderildi.",
                        Response = responseContent
                    };
                }
                else
                {
                    return new SmsResult
                    {
                        Success = false,
                        Message = $"SMS gönderilemedi: {response.StatusCode}",
                        Response = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                return new SmsResult
                {
                    Success = false,
                    Message = $"SMS gönderilirken hata oluþtu: {ex.Message}",
                    Response = null
                };
            }
        }

        /// <summary>
        /// Birden fazla numaraya ayný SMS'i gönderir
        /// </summary>
        public async Task<SmsResult> SendBulkSmsAsync(string[] phoneNumbers, string message)
        {
            try
            {
                var destinations = phoneNumbers
                    .Select(p => new { to = FormatPhoneNumber(p) })
                    .ToArray();

                var requestBody = new
                {
                    messages = new[]
                    {
                        new
                        {
                            destinations = destinations,
                            from = _senderName,
                            text = message
                        }
                    }
                };

                var json = JsonSerializer.Serialize(requestBody);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync($"{_baseUrl}/sms/2/text/advanced", content);
                var responseContent = await response.Content.ReadAsStringAsync();

                if (response.IsSuccessStatusCode)
                {
                    return new SmsResult
                    {
                        Success = true,
                        Message = $"{phoneNumbers.Length} numaraya SMS baþarýyla gönderildi.",
                        Response = responseContent
                    };
                }
                else
                {
                    return new SmsResult
                    {
                        Success = false,
                        Message = $"Toplu SMS gönderilemedi: {response.StatusCode}",
                        Response = responseContent
                    };
                }
            }
            catch (Exception ex)
            {
                return new SmsResult
                {
                    Success = false,
                    Message = $"Toplu SMS gönderilirken hata oluþtu: {ex.Message}",
                    Response = null
                };
            }
        }

        /// <summary>
        /// Servis tamamlandýðýnda müþteriye bildirim gönderir
        /// </summary>
        public async Task<SmsResult> SendServisTamamlandiAsync(string phoneNumber, string musteriAdi, string cihazBilgisi)
        {
            var message = $"Sayýn {musteriAdi}, {cihazBilgisi} Cihazýnýzýn servisi tamamlanmýþtýr. " +
                         $"Cihazýnýzý teslim almak için servisimize bekleriz. Teknik Servis";
            return await SendSmsAsync(phoneNumber, message);
        }

        /// <summary>
        /// Randevu hatýrlatmasý gönderir
        /// </summary>
        public async Task<SmsResult> SendRandevuHatirlatmaAsync(string phoneNumber, string musteriAdi, DateTime randevuTarihi)
        {
            var message = $"Sayýn {musteriAdi}, {randevuTarihi:dd.MM.yyyy HH:mm} tarihli randevunuzu hatýrlatmak isteriz. " +
                         $"Teknik Servis";
            return await SendSmsAsync(phoneNumber, message);
        }

        /// <summary>
        /// Servis durumu güncelleme bildirimi gönderir
        /// </summary>
        public async Task<SmsResult> SendServisDurumuAsync(string phoneNumber, string musteriAdi, string cihazBilgisi, string yeniDurum)
        {
            var message = $"Sayýn {musteriAdi}, {cihazBilgisi} cihazýnýzýn servis durumu güncellendi: {yeniDurum}. Teknik Servis";
            return await SendSmsAsync(phoneNumber, message);
        }

        /// <summary>
        /// Ödeme hatýrlatmasý gönderir
        /// </summary>
        public async Task<SmsResult> SendOdemeHatirlatmaAsync(string phoneNumber, string musteriAdi, decimal kalanBorc)
        {
            var message = $"Sayýn {musteriAdi}, servis ücretinden kalan {kalanBorc:N2} TL borcunuz bulunmaktadýr. " +
                         $"Ödeme için servisimize bekleriz. Teknik Servis";
            return await SendSmsAsync(phoneNumber, message);
        }

        /// <summary>
        /// Telefon numarasýný uluslararasý formata çevirir
        /// </summary>
        private string FormatPhoneNumber(string phoneNumber)
        {
            // Boþluklarý ve özel karakterleri temizle
            var cleaned = new string(phoneNumber.Where(char.IsDigit).ToArray());

            // Türkiye için formatlama
            if (cleaned.StartsWith("0"))
            {
                cleaned = "90" + cleaned.Substring(1);
            }
            else if (!cleaned.StartsWith("90") && cleaned.Length == 10)
            {
                cleaned = "90" + cleaned;
            }

            return cleaned;
        }

        /// <summary>
        /// API baðlantýsýný test eder
        /// </summary>
        public async Task<SmsResult> TestConnectionAsync()
        {
            try
            {
                var response = await _httpClient.GetAsync($"{_baseUrl}/sms/1/inbox/reports");
                
                if (response.IsSuccessStatusCode)
                {
                    return new SmsResult
                    {
                        Success = true,
                        Message = "Infobip API baðlantýsý baþarýlý!",
                        Response = null
                    };
                }
                else
                {
                    return new SmsResult
                    {
                        Success = false,
                        Message = $"API baðlantý hatasý: {response.StatusCode}",
                        Response = await response.Content.ReadAsStringAsync()
                    };
                }
            }
            catch (Exception ex)
            {
                return new SmsResult
                    {
                        Success = false,
                        Message = $"Baðlantý hatasý: {ex.Message}",
                        Response = null
                    };
            }
        }
    }

    public class SmsResult
    {
        public bool Success { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Response { get; set; }
    }
}
