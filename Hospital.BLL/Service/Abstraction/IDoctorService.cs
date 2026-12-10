
using Hospital.BLL.ModelVM.Doctor;

namespace Hospital.BLL.Service.Abstraction
{
    public interface IDoctorService
    {
        public (bool, string) Creat(CreatDoctorVM creatDoctorVM);
        public (bool, string?, EditDoctorVM?) Edit(EditDoctorVM editDoctor);
        public (bool, string?, DoctorVM?) Delete(string DoctorId);
        public (bool, string?, List<GetAllVM>?) GetAll();

    }
}
