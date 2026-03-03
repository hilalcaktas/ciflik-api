using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Exceptions
{
    public static class ErrorMessages
    {
        public static readonly Dictionary<int, string> Messages = new()
        {
            // Auth - 1...
            [1001] = "Kullanıcı adı zaten kullanımda.",
            [1002] = "Geçersiz kullanıcı adı veya şifre.",

            // User - 2...
            [2001] = "Kullanıcı bulunamadı.",
            [2002] = "Bu kullanıcı adı zaten alınmış.",

            // Farm - 3...
            [3001] = "Çiftlik bulunamadı.",
            [3002] = "Zaten bir çiftliğiniz mevcut.",

            // Animal - 4...
            [4001] = "Geçersiz hayvan tipi.",
            [4002] = "Yetersiz bakiye.",
            [4003] = "Hayvan satın almak için önce bir çiftlik oluşturmanız gerekiyor.",
            [4004] = "Hayvan bulunamadı veya zaten ölü.",

            // Product - 5...
            [5001] = "Ürün bulunamadı veya zaten satıldı.",
        };

        public static string Get(ErrorCodes code)
            => Messages.TryGetValue((int)code, out var msg) ? msg : "Bilinmeyen bir hata oluştu.";
    }
}
