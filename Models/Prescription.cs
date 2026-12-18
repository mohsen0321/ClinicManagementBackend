using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace clinicsystembackend.Models
{
    // جدول الروشتة الطبية
    public class Prescription
    {
        [Key]
        public int Id { get; set; }

        // ربط الروشتة بالحجز المحدد (One-to-One)
        public int AppointmentId { get; set; }
        public Appointment Appointment { get; set; } = null!;

        // المريض صاحب الروشتة
        public int PatientId { get; set; }
        public Patient Patient { get; set; } = null!;

        // الطبيب الذي كتب الروشتة
        public int DoctorId { get; set; }
        public Doctor Doctor { get; set; } = null!;

        // التشخيص الطبي
        [Required(ErrorMessage = "التشخيص الطبي مطلوب"), MaxLength(500)]
        public string Diagnosis { get; set; } = string.Empty;

        // إرشادات ونصائح إضافية للمريض
        [MaxLength(1000)]
        public string? Instructions { get; set; }

        // تاريخ كتابة الروشتة
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // قائمة الأدوية المكتوبة في هذه الروشتة
        public ICollection<PrescriptionItem> Items { get; set; } = new List<PrescriptionItem>();
    }
}