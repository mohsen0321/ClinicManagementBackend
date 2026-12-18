using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using clinicsystembackend.Data;
using clinicsystembackend.DTOs;
using clinicsystembackend.Models;

namespace clinicsystembackend.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize] // يتطلب تسجيل الدخول
    public class PrescriptionsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        public PrescriptionsController(ApplicationDbContext context)
        {
            _context = context;
        }

        private int GetCurrentUserId()
        {
            var claim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            return int.TryParse(claim, out int id) ? id : 0;
        }

        private bool IsAdmin()
        {
            return User.IsInRole("Admin");
        }

        // 1. إنشاء روشتة جديدة لحجز محدد (للأدمن أو الطبيب)
        [Authorize(Roles = "Admin")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePrescriptionDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (dto.Items == null || !dto.Items.Any())
                return BadRequest(new { message = "يرجى إضافة دواء واحد على الأقل للروشتة" });

            // التأكد من وجود الحجز
            var appointment = await _context.Appointments
                .Include(a => a.Doctor)
                .Include(a => a.Patient)
                .FirstOrDefaultAsync(a => a.Id == dto.AppointmentId);

            if (appointment == null)
                return NotFound(new { message = "الحجز غير موجود" });

            // التأكد من عدم وجود روشتة سابقة لنفس الحجز
            bool exists = await _context.Prescriptions.AnyAsync(p => p.AppointmentId == dto.AppointmentId);
            if (exists)
                return Conflict(new { message = "تم إصدار روشتة لهذا الحجز مسبقاً" });

            // تحويل حالة الحجز إلى Completed تلقائياً إذا لم تكن كذلك
            if (appointment.Status != "Completed")
            {
                appointment.Status = "Completed";
            }

            // إنشاء الروشتة
            var prescription = new Prescription
            {
                AppointmentId = appointment.Id,
                PatientId = appointment.PatientId,
                DoctorId = appointment.DoctorId,
                Diagnosis = dto.Diagnosis.Trim(),
                Instructions = dto.Instructions?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            // إضافة الأدوية
            foreach (var item in dto.Items)
            {
                prescription.Items.Add(new PrescriptionItem
                {
                    MedicineName = item.MedicineName.Trim(),
                    Dosage = item.Dosage.Trim(),
                    Frequency = item.Frequency.Trim(),
                    Duration = item.Duration.Trim()
                });
            }

            _context.Prescriptions.Add(prescription);
            await _context.SaveChangesAsync();

            return StatusCode(StatusCodes.Status201Created, new { message = "تم إصدار الروشتة الطبية بنجاح", prescriptionId = prescription.Id });
        }

        // 2. جلب روشتة حجز محدد (للمريض صاحب الحجز أو للإدارة)
        [HttpGet("appointment/{appointmentId}")]
        public async Task<IActionResult> GetByAppointmentId(int appointmentId)
        {
            var currentUserId = GetCurrentUserId();
            var isAdmin = IsAdmin();

            var prescription = await _context.Prescriptions
                .Include(p => p.Items)
                .Include(p => p.Patient).ThenInclude(pt => pt.User)
                .Include(p => p.Doctor).ThenInclude(d => d.User)
                .Include(p => p.Doctor).ThenInclude(d => d.Specialty)
                .Include(p => p.Doctor).ThenInclude(d => d.Clinic)
                .FirstOrDefaultAsync(p => p.AppointmentId == appointmentId);

            if (prescription == null)
                return NotFound(new { message = "لا توجد روشتة مسجلة لهذا الحجز بعد" });

            // حماية: المريض لا يرى إلا روشتته الخاصة
            if (!isAdmin && prescription.PatientId != currentUserId)
                return Forbid();

            var dto = new PrescriptionDetailDto
            {
                Id = prescription.Id,
                AppointmentId = prescription.AppointmentId,
                PatientId = prescription.PatientId,
                PatientName = $"{prescription.Patient.User.FirstName} {prescription.Patient.User.LastName}",
                DoctorId = prescription.DoctorId,
                DoctorName = $"{prescription.Doctor.User.FirstName} {prescription.Doctor.User.LastName}",
                SpecialtyName = prescription.Doctor.Specialty.Name,
                ClinicName = prescription.Doctor.Clinic.Name,
                ClinicAddress = prescription.Doctor.Clinic.Address,
                ClinicPhone = prescription.Doctor.Clinic.PhoneNumber,
                Diagnosis = prescription.Diagnosis,
                Instructions = prescription.Instructions,
                CreatedAt = prescription.CreatedAt,
                Items = prescription.Items.Select(i => new PrescriptionItemDto
                {
                    MedicineName = i.MedicineName,
                    Dosage = i.Dosage,
                    Frequency = i.Frequency,
                    Duration = i.Duration
                }).ToList()
            };

            return Ok(dto);
        }

        // 3. كل الروشتات الخاصة بالمريض الحالي
        [Authorize(Roles = "Patient")]
        [HttpGet("my-prescriptions")]
        public async Task<IActionResult> GetMyPrescriptions()
        {
            var patientId = GetCurrentUserId();

            var prescriptions = await _context.Prescriptions
                .Where(p => p.PatientId == patientId)
                .Include(p => p.Items)
                .Include(p => p.Doctor).ThenInclude(d => d.User)
                .Include(p => p.Doctor).ThenInclude(d => d.Specialty)
                .Include(p => p.Doctor).ThenInclude(d => d.Clinic)
                .OrderByDescending(p => p.CreatedAt)
                .Select(p => new PrescriptionDetailDto
                {
                    Id = p.Id,
                    AppointmentId = p.AppointmentId,
                    PatientId = p.PatientId,
                    DoctorId = p.DoctorId,
                    DoctorName = $"{p.Doctor.User.FirstName} {p.Doctor.User.LastName}",
                    SpecialtyName = p.Doctor.Specialty.Name,
                    ClinicName = p.Doctor.Clinic.Name,
                    Diagnosis = p.Diagnosis,
                    Instructions = p.Instructions,
                    CreatedAt = p.CreatedAt,
                    Items = p.Items.Select(i => new PrescriptionItemDto
                    {
                        MedicineName = i.MedicineName,
                        Dosage = i.Dosage,
                        Frequency = i.Frequency,
                        Duration = i.Duration
                    }).ToList()
                })
                .ToListAsync();

            return Ok(prescriptions);
        }
    }
}