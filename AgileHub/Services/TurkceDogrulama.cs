using System.ComponentModel.DataAnnotations;
using System.Reflection;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Mvc.ModelBinding.Metadata;

namespace AgileHub.Services
{
    // Model bağlama ve API doğrulama hatalarının Türkçe karşılıkları (bkz. Program.cs).
    // Formlardaki [Required], [MaxLength] gibi özniteliklerin mesajları zaten Türkçe; burada yalnızca
    // çerçevenin kendi ürettiği İngilizce mesajlar değiştirilir.
    public static class TurkceDogrulama
    {
        private const string GovdeOkunamadi = "İstek gövdesi okunamadı. Alanların türünü kontrol et.";
        private const string GovdeBos = "İstek gövdesi boş olamaz.";

        // Formlar için iki ayar: model bağlama mesajları ve kendi mesajı olmayan doğrulama özniteliklerinin
        // (ör. int/DateTime alanlarına çerçevenin kendiliğinden eklediği [Required]) Türkçe varsayılanı.
        public static void FormMesajlariniAyarla(MvcOptions o)
        {
            ModelBaglamaMesajlariniAyarla(o.ModelBindingMessageProvider);
            o.ModelMetadataDetailsProviders.Add(new VarsayilanMesajlar());
        }

        // Form alanına yanlış türde değer gelince (ör. story point'e "abc") gösterilen mesajlar.
        // alan: [Display] adı (ör. "Story point"); deger: kullanıcının yazdığı metin.
        private static void ModelBaglamaMesajlariniAyarla(DefaultModelBindingMessageProvider m)
        {
            m.SetValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
            m.SetValueMustBeANumberAccessor(alan => $"{alan} bir sayı olmalıdır.");
            m.SetNonPropertyValueMustBeANumberAccessor(() => "Bu alan bir sayı olmalıdır.");
            m.SetAttemptedValueIsInvalidAccessor((deger, alan) => $"'{deger}' değeri {alan} için geçerli değil.");
            m.SetNonPropertyAttemptedValueIsInvalidAccessor(deger => $"'{deger}' geçerli bir değer değil.");
            m.SetUnknownValueIsInvalidAccessor(alan => $"{alan} için girilen değer geçerli değil.");
            m.SetNonPropertyUnknownValueIsInvalidAccessor(() => "Girilen değer geçerli değil.");
            m.SetMissingBindRequiredValueAccessor(alan => $"{alan} için bir değer girilmeli.");
            m.SetMissingKeyOrValueAccessor(() => "Bir değer girilmeli.");
            m.SetMissingRequestBodyRequiredValueAccessor(() => GovdeBos);
            m.SetValueMustNotBeNullAccessor(alan => $"{alan} boş bırakılamaz.");
        }

        // [ApiController] uçlarında geçersiz model durumunun yanıtı. Yalnızca /api istekleri Türkçe
        // ValidationProblemDetails'e çevrilir; JSON okuma hataları iç tip adlarını göstermeden tek mesaja,
        // enum alanları geçerli değer listesine dönüşür. Diğer alan mesajları (Türkçe öznitelikler) olduğu gibi kalır.
        public static void ApiDogrulamaYanitiniAyarla(ApiBehaviorOptions o)
        {
            var varsayilan = o.InvalidModelStateResponseFactory;

            o.InvalidModelStateResponseFactory = baglam =>
            {
                if (!baglam.HttpContext.Request.Path.StartsWithSegments("/api"))
                {
                    return varsayilan(baglam);
                }

                var hatalar = TurkceHatalar(baglam);
                var modelDurumu = new ModelStateDictionary();
                foreach (var (alan, mesajlar) in hatalar)
                {
                    foreach (var mesaj in mesajlar)
                    {
                        modelDurumu.AddModelError(alan, mesaj);
                    }
                }

                var fabrika = baglam.HttpContext.RequestServices.GetRequiredService<ProblemDetailsFactory>();
                var problem = fabrika.CreateValidationProblemDetails(
                    baglam.HttpContext,
                    modelDurumu,
                    StatusCodes.Status400BadRequest,
                    title: "Geçersiz istek",
                    detail: hatalar.SelectMany(h => h.Value).FirstOrDefault());

                return new BadRequestObjectResult(problem) { ContentTypes = { "application/problem+json" } };
            };
        }

        private static Dictionary<string, List<string>> TurkceHatalar(ActionContext baglam)
        {
            var govdeParametresi = baglam.ActionDescriptor.Parameters
                .FirstOrDefault(p => p.BindingInfo?.BindingSource == BindingSource.Body);
            var jsonHatasiVar = baglam.ModelState.Keys.Any(JsonYoluMu);
            var hatalar = new Dictionary<string, List<string>>();

            void Ekle(string alan, string mesaj)
            {
                if (!hatalar.TryGetValue(alan, out var liste))
                {
                    hatalar[alan] = liste = [];
                }

                if (!liste.Contains(mesaj))
                {
                    liste.Add(mesaj);
                }
            }

            foreach (var (anahtar, girdi) in baglam.ModelState)
            {
                if (girdi.Errors.Count == 0)
                {
                    continue;
                }

                if (JsonYoluMu(anahtar))
                {
                    // "$.oncelik" → "oncelik"; "$" ya da "$.etiketler[0]" gibi yollarda ilk alan adı.
                    var alan = anahtar.Length > 2 ? anahtar[2..].Split('.', '[')[0] : null;
                    var enumAdlari = alan is null ? null : EnumAdlari(govdeParametresi?.ParameterType, alan);

                    if (alan is not null && enumAdlari is not null)
                    {
                        Ekle(alan, $"Geçerli değerler: {string.Join(", ", enumAdlari)}.");
                    }
                    else
                    {
                        Ekle("govde", GovdeOkunamadi);
                    }

                    continue;
                }

                // Gövde okunamayınca parametre boş kalır ve çerçeve "The istek field is required." ekler;
                // JSON hatası zaten yazıldıysa tekrar etme, yoksa gövde boş demektir.
                if (anahtar.Length == 0 || anahtar == govdeParametresi?.Name)
                {
                    if (!jsonHatasiVar)
                    {
                        Ekle("govde", GovdeBos);
                    }

                    continue;
                }

                foreach (var hata in girdi.Errors)
                {
                    var mesaj = hata.ErrorMessage;
                    // Öznitelik mesajı olmayan ya da çerçevenin İngilizce/iç tip adlı mesajları genel mesaja çevrilir.
                    if (string.IsNullOrEmpty(mesaj) || mesaj.Contains("AgileHub.") || mesaj.StartsWith("The "))
                    {
                        mesaj = "Girilen değer geçerli değil.";
                    }

                    Ekle(anahtar, mesaj);
                }
            }

            if (hatalar.Count == 0)
            {
                Ekle("govde", GovdeOkunamadi);
            }

            return hatalar;
        }

        // Controller'ın kendisinin döndürdüğü ValidationProblem(...) yanıtları (ör. kayıtta Identity şifre hataları)
        // yukarıdaki fabrikadan geçmez; çerçevenin İngilizce varsayılan başlığı burada Türkçeleşir.
        public static void ProblemBasliklariniAyarla(ProblemDetailsOptions o)
        {
            o.CustomizeProblemDetails = baglam =>
            {
                if (baglam.ProblemDetails.Title == "One or more validation errors occurred.")
                {
                    baglam.ProblemDetails.Title = "Geçersiz istek";
                }
            };
        }

        // Mesajı verilmemiş doğrulama özniteliklerine Türkçe varsayılan ({0} alanın [Display] adı).
        // Özniteliğin kendi ErrorMessage'ı varsa dokunulmaz; bu yüzden mevcut Türkçe mesajlar aynı kalır.
        private sealed class VarsayilanMesajlar : IValidationMetadataProvider
        {
            public void CreateValidationMetadata(ValidationMetadataProviderContext context)
            {
                foreach (var oznitelik in context.ValidationMetadata.ValidatorMetadata.OfType<ValidationAttribute>())
                {
                    if (oznitelik.ErrorMessage is not null || oznitelik.ErrorMessageResourceName is not null)
                    {
                        continue;
                    }

                    oznitelik.ErrorMessage = oznitelik switch
                    {
                        RequiredAttribute => "{0} zorunludur.",
                        EmailAddressAttribute => "Geçerli bir e-posta adresi girin.",
                        MaxLengthAttribute or StringLengthAttribute => "{0} en fazla {1} karakter olabilir.",
                        MinLengthAttribute => "{0} en az {1} karakter olmalıdır.",
                        RangeAttribute => "{0} {1} ile {2} arasında olmalıdır.",
                        _ => null
                    };
                }

                // int, DateTime, enum gibi boş olamayan alanlara çerçeve istemci tarafında kendi (İngilizce mesajlı)
                // [Required]'ını ekler. Burada Türkçe mesajlı olanı eklenince çerçeve kendininkini eklemez.
                // Değer türü hiçbir zaman null olmadığı için sunucu tarafında davranış değişmez.
                var tip = context.Key.ModelType;
                if (context.Key.MetadataKind == ModelMetadataKind.Property
                    && tip.IsValueType
                    && Nullable.GetUnderlyingType(tip) is null
                    && !context.ValidationMetadata.ValidatorMetadata.OfType<RequiredAttribute>().Any())
                {
                    context.ValidationMetadata.ValidatorMetadata.Add(new RequiredAttribute { ErrorMessage = "{0} zorunludur." });
                }
            }
        }

        private static bool JsonYoluMu(string anahtar) => anahtar == "$" || anahtar.StartsWith("$.") || anahtar.StartsWith("$[");

        // İstek kaydında bu adda (büyük/küçük harf duyarsız) enum özelliği varsa geçerli adları.
        private static string[]? EnumAdlari(Type? istekTipi, string alan)
        {
            var ozellik = istekTipi?.GetProperty(alan, BindingFlags.Public | BindingFlags.Instance | BindingFlags.IgnoreCase);
            if (ozellik is null)
            {
                return null;
            }

            var tip = Nullable.GetUnderlyingType(ozellik.PropertyType) ?? ozellik.PropertyType;
            return tip.IsEnum ? Enum.GetNames(tip) : null;
        }
    }
}
