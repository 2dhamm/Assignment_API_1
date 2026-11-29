namespace HealthcareApi.DTOs.Appointment;

            public class UpdateAppointmentDto
            {
    public int Id { get; set; }
                public int PatientId { get; set; }
public int DoctorId { get; set; }
public DateTime AppointmentDate { get; set; }
            }
