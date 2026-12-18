using System.ComponentModel.DataAnnotations;

namespace clinicsystembackend.Models
{
    // جدول تفاصيل الأدوية داخل كل روشتة
    public class PrescriptionItem
    {
        [Key]
        public int Id { get; set; }

        // الروشتة التابع لها هذا الدواء
        public int PrescriptionId { get; set; }
        public Prescription Prescription { get; set; } = null!;

        // اسم الدواء
        [Required(ErrorMessage = "اسم الدواء مطلوب"), MaxLength(150)]
        public string MedicineName { get; set; } = string.Empty;

        // الجرعة، مثل: قرص واحد، ملعقة 5 مل...
        [Required(ErrorMessage = "الجرعة مطلوبة"), MaxLength(100)]
        public string Dosage { get; set; } = string.Empty;

        // التكرار، مثل: 3 مرات يومياً، كل 8 ساعات بعد الأكل...
        [Required(ErrorMessage = "تكرار الجرعة مطلوب"), MaxLength(100)]
        public string Frequency { get; set; } = string.Empty;

        // مدة العلاج، مثل: لمدة 5 أيام، لمدة أسبوعين...
        [Required(ErrorMessage = "مدة العلاج مطلوبة"), MaxLength(100)]
        public string Duration { get; set; } = string.Empty;
    }
}