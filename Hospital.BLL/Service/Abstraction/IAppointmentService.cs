namespace Hospital.BLL.Service.Abstraction
{
    public interface IAppointmentService
    {
        public (bool, string?) Create(CreateAppointmentVM createAppointmentVM);
        public (bool, string?, EditAppointmentVM?) Edit(EditAppointmentVM editAppointmentVM);
        public (bool, string?, AppointmentVM?) Delete(string AppointmentID);
        public (bool, string?, List<GetAllAppointmentVM>?) GetAll();
        public (bool, string?, AppointmentVM?) Save(AppointmentVM appointmentVM);
    }
}