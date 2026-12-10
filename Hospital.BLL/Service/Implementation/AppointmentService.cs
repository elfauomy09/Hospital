 
namespace Hospital.BLL.Service.Implementation
{
    public class AppointmentService : IAppointmentService
    {
        private readonly IAppointmentRepo appointmentRepo;

        public AppointmentService(IAppointmentRepo appointmentRepo)
        {
            this.appointmentRepo = appointmentRepo;
        }

        public (bool, string?) Create(CreateAppointmentVM createAppointmentVM)
        {
            try
            {
                if (createAppointmentVM is null)
                    return (false, "Invalid appointment data");

                if (createAppointmentVM.AppointmentDate == default || createAppointmentVM.AppointmentDate < DateTime.Now)
                    return (false, "Invalid appointment date");

                

                var newAppointment = new Appointment
                {
                    AppointmentDate = createAppointmentVM.AppointmentDate,
                    Status = createAppointmentVM.Status, 
                    DoctorId = createAppointmentVM.DoctorId,
                    PatientId = createAppointmentVM.PatientId
                };

                appointmentRepo.Create(newAppointment);
                return (false, null);
            }
            catch (Exception ex)
            {
                return (true, ex.Message);
            }
        }

        public (bool, string?, AppointmentVM?) Delete(string AppointmentID)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(AppointmentID))
                    return (false, "Invalid appointment ID", null);

               
                int id = int.Parse(AppointmentID);
                var result = appointmentRepo.GetById(id);

                if (result.Item3 is null)
                    return (false, "Appointment not found", null);

                var deletedAppointmentVm = new AppointmentVM
                {
                    Id = result.Item3.AppointmentId,
                    AppointmentDate = result.Item3.AppointmentDate,
                    DoctorId = result.Item3.DoctorId,
                    PatientId = result.Item3.PatientId
                };

                appointmentRepo.Delete(id);
                return (true, null, deletedAppointmentVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, EditAppointmentVM?) Edit(EditAppointmentVM editAppointmentVM)
        {
            try
            {
                if (editAppointmentVM is null)
                    return (false, "Invalid appointment data", null);

                if (editAppointmentVM.AppointmentDate == default || editAppointmentVM.AppointmentDate < DateTime.Now)
                    return (false, "Invalid appointment date", null);

                int id = int.Parse(editAppointmentVM.Id);
                var oldAppointment = appointmentRepo.GetById(id);

                if (oldAppointment.Item3 is null)
                    return (false, "Appointment not found", null);

                var newEditAppointment = new Appointment
                {
                    AppointmentDate = editAppointmentVM.AppointmentDate,
                    DoctorId = editAppointmentVM.DoctorId,
                    PatientId = editAppointmentVM.PatientId
                };

                appointmentRepo.Edit(newEditAppointment, oldAppointment.Item3.AppointmentId);
                return (true, null, editAppointmentVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<GetAllAppointmentVM>?) GetAll()
        {
            try
            {
                var result = appointmentRepo.GetAll(a => true); 

                if (result.Item1)
                    return (false, result.Item2 ?? "No appointments found", new List<GetAllAppointmentVM>());

                var getAllAppointmentVm = result.Item3?
                    .Select(a => new GetAllAppointmentVM
                    {
                        Id = a.AppointmentId,
                        AppointmentDate = a.AppointmentDate,
                        DoctorId = a.DoctorId,
                        PatientId = a.PatientId
                    })
                    .ToList() ?? new List<GetAllAppointmentVM>();

                return (true, null, getAllAppointmentVm);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetAllAppointmentVM>());
            }
        }

        public (bool, string?, AppointmentVM?) Save(AppointmentVM appointmentVM)
        {
            try
            {
                if (appointmentVM is null)
                    return (false, "Invalid appointment data", new AppointmentVM());

                if (appointmentVM.AppointmentDate == default || appointmentVM.AppointmentDate < DateTime.Now)
                    return (false, "Invalid appointment date", new AppointmentVM());

                var existingAppointment = appointmentRepo.GetById(appointmentVM.Id);

                if (existingAppointment.Item3 is not null)
                {
                    var updatedAppointment = new Appointment
                    {
                        AppointmentDate = appointmentVM.AppointmentDate,
                        DoctorId = appointmentVM.DoctorId,
                        PatientId = appointmentVM.PatientId
                    };
                    appointmentRepo.Edit(updatedAppointment, existingAppointment.Item3.AppointmentId);
                }
                else
                {
                    var newAppointment = new Appointment
                    {
                        AppointmentDate = appointmentVM.AppointmentDate,
                        DoctorId = appointmentVM.DoctorId,
                        PatientId = appointmentVM.PatientId
                    };
                    appointmentRepo.Create(newAppointment);
                }

                return (true, null, appointmentVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new AppointmentVM());
            }
        }
    }
}