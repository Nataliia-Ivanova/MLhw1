using System.ComponentModel.DataAnnotations;

namespace MLhw1.Models
{
    public class HeartPredictionViewModel
    {
        [Display(Name = "Вік (років)")]
        [Required(ErrorMessage = "Введіть вік")]
        [Range(1, 120, ErrorMessage = "Вік має бути від 1 до 120 років")]
        public float Age { get; set; }

        [Display(Name = "Стать")]
        public float Sex { get; set; }

        [Display(Name = "Тип болю в грудях")]
        public float Cp { get; set; }

        [Display(Name = "Артеріальний тиск у стані спокою (мм рт. ст.)")]
        [Required(ErrorMessage = "Введіть тиск")]
        public float Trestbps { get; set; }

        [Display(Name = "Рівень холестерину (мг/дл)")]
        [Required(ErrorMessage = "Введіть рівень холестерину")]
        public float Chol { get; set; }

        [Display(Name = "Рівень цукру в крові натщесерце > 120 мг/дл")]
        public float Fbs { get; set; }

        [Display(Name = "Результати ЕКГ у стані спокою")]
        public float Restecg { get; set; }

        [Display(Name = "Максимальний пульс під час навантаження")]
        [Required(ErrorMessage = "Введіть максимальний пульс")]
        public float Thalach { get; set; }

        [Display(Name = "Стенокардія, викликана навантаженням")]
        public float Exang { get; set; }

        [Display(Name = "Депресія сегмента ST (Oldpeak)")]
        [Required(ErrorMessage = "Введіть значення (наприклад: 1,5)")]
        public float Oldpeak { get; set; }

        [Display(Name = "Нахил ST сегмента під час навантаження")]
        public float Slope { get; set; }

        [Display(Name = "Кількість великих судин (0-3)")]
        public float Ca { get; set; }

        [Display(Name = "Результат тесту з талієм")]
        public float Thal { get; set; }
    }
}