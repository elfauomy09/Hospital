
using Hospital.BLL.ModelVM.Doctor;
using Hospital.BLL.ModelVM.Doctorschedule;

namespace Hospital.BLL.Service.Abstraction
{
    public interface IDoctorScheduleService
    {
        public (bool, string) Creat(CreatScheduleVM scheduleVM);
        public (bool, string?, EditeScheduleVM?) Edit(EditeScheduleVM editeScheduleVM);
        public (bool, string?, DoctorScheduleVM?) Delete(string DoctorScheduleId);
        public (bool, string?, List<GetallScheduleVm>?) GetAll();
    }
}
