namespace HealthcareApi.DTOs.Appointment;

            public class ReadAppointmentDto
            {
                public int PatientId { get; set; }
public int DoctorId { get; set; }
public DateTime AppointmentDate { get; set; }
            }
