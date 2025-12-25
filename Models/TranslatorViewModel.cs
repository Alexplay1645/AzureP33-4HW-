using System.ComponentModel.DataAnnotations;

namespace AzureP33.Models
{
    public class TranslatorViewModel
    {
        public string SourceLanguage { get; set; } = "uk";
        public string TargetLanguage { get; set; } = "en";

        [Required(ErrorMessage = "Введіть текст для перекладу")]
        [MinLength(2, ErrorMessage = "Текст повинен містити щонайменше 2 символи")]
        public string InputText { get; set; }

        public string TranslatedText { get; set; }
    }
}
