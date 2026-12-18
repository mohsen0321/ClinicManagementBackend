using System.ComponentModel.DataAnnotations;

namespace clinicsystembackend.DTOs
{
    // تفاصيل كل دواء يكتبه الطبيب
    public class PrescriptionItemDto
    {
        [Required(ErrorMessage = "اسم الدواء مطلوب"), MaxLength(150)]
        public string MedicineName { get; set; } = string.Empty;

        [Required(ErrorMessage = "الجرعة مطلوبة"), MaxLength(100)]
        public string Dosage { get; set; } = string.Empty; // مثال: قرص واحد، 5 مل

        [Required(ErrorMessage = "التكرار مطلوب"), MaxLength(100)]
        public string Frequency { get; set; } = string.Empty; // مثال: كل 8 ساعات بعد الأكل

        [Required(ErrorMessage = "المدة مطلوبة"), MaxLength(100)]
        public string Duration { get; set; } = string.Empty; // مثال: لمدة 7 أيام
    }

    // لإنشاء روشتة جديدة للكشف
    public class CreatePrescriptionDto
    {
        [Required]
        public int AppointmentId { get; set; }

        [Required(ErrorMessage = "التشخيص الطبي مطلوب"), MaxLength(500)]
        public string Diagnosis { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Instructions { get; set; }

        // قائمة الأدوية (يجب أن تحتوي على دواء واحد على الأقل)
        [Required(ErrorMessage = "يرجى كتابة دواء واحد على الأقل")]
        public List<PrescriptionItemDto> Items { get; set; } = new();
    }

    // لعرض الروشتة كاملة للمريض وللطبيب
    public class PrescriptionDetailDto
    {
        public int Id { get; set; }
        public int AppointmentId { get; set; }
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string SpecialtyName { get; set; } = string.Empty;
        public string ClinicName { get; set; } = string.Empty;
        public string ClinicAddress { get; set; } = string.Empty;
        public string ClinicPhone { get; set; } = string.Empty;
        public string Diagnosis { get; set; } = string.Empty;
        public string? Instructions { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PrescriptionItemDto> Items { get; set; } = new();
    }
}