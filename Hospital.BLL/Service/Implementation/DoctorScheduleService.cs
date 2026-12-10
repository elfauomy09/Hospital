
using Hospital.BLL.ModelVM.Doctor;
using Hospital.BLL.ModelVM.Doctorschedule;

namespace Hospital.BLL.Service.Implementation
{
    public class DoctorScheduleService : IDoctorScheduleService
    {
        private  IDoctorScheduleRepo Schedulerepo;
        public DoctorScheduleService(IDoctorScheduleRepo Schedulerepo)
        {
         this.Schedulerepo = Schedulerepo;   
        }
        public (bool, string) Creat(CreatScheduleVM scheduleVM)
        {
            try
            {
                var check_schedule = Schedulerepo.GetAll(a => a.DayOfWeek == scheduleVM.DayOfWeek && a.StartTime == scheduleVM.StartTime && a.EndTime==scheduleVM.EndTime);

                if (!check_schedule.Item1)
                    return (true, "schedule must be unique");
                DoctorSchedule schedule = new DoctorSchedule(scheduleVM.DayOfWeek, scheduleVM.StartTime, scheduleVM.EndTime);
                var result = Schedulerepo.Create(schedule);
                return result;

            }
            catch (Exception ex)
            {

                return (true, ex.Message);
            }
        }

        public (bool, string?, DoctorScheduleVM?) Delete(string DoctorScheduleId)
        {
            try
            {

                if (string.IsNullOrWhiteSpace(DoctorScheduleId))
                    return (false, "Invalid DoctorScheduleID", null);
                var result = Schedulerepo.GetAll(u => u.DoctorScheduleId == DoctorScheduleId);

                if (result.Item3 == null || !result.Item3.Any())
                    return (false, "DoctorSchedule Not Found", null);

                var doctor = result.Item3.FirstOrDefault();

                var deletedDoctor = new DoctorScheduleVM
                {
                   DoctorScheduleId  = doctor.DoctorScheduleId,
                    DayOfWeek = doctor.DayOfWeek,
                    StartTime = doctor.StartTime,
                    EndTime = doctor.EndTime,
                   
                };
                Schedulerepo.Delete(DoctorScheduleId);

                return (true, null, deletedDoctor);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        //public (bool, string?, DoctorScheduleVM?) Delete(int DoctorScheduleId)
        //{
        //    throw new NotImplementedException();
        //}

        public (bool, string?, EditeScheduleVM?) Edit(EditeScheduleVM editeScheduleVM)
        {
            try
            {
                
                if (editeScheduleVM == null)
                    return (false, "Invalid Data", null);

                
                if (string.IsNullOrWhiteSpace(editeScheduleVM.DoctorScheduleId))
                    return (false, "Invalid DoctorSchedule ID", null);

                var result = Schedulerepo.GetById(editeScheduleVM.DoctorScheduleId);

                if (result.Item1)
                    return (false, result.Item2, null);

             
                var newSchedule = new DoctorSchedule(
                    editeScheduleVM.DayOfWeek,
                    editeScheduleVM.StartTime,
                    editeScheduleVM.EndTime)
                {
                    IsAvailable = editeScheduleVM.IsAvailable
                };

                var updateResult = Schedulerepo.Edite(
                    newSchedule,
                    editeScheduleVM .DoctorScheduleId
                );

                if (updateResult.Item1)
                    return (false, updateResult.Item2, null);

                return (true, null, editeScheduleVM);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, null);
            }
        }

        public (bool, string?, List<GetallScheduleVm>?) GetAll()
        {
            try
            {
                var result = Schedulerepo.GetAll(u => true);

                if (!result.Item1)
                    return (false, result.Item2 ?? "No doctorschedul found", new List<GetallScheduleVm>());

                var getalldoctor = result.Item3?.Select(u => new GetallScheduleVm
                { DoctorScheduleId = u.DoctorScheduleId, DayOfWeek = u.DayOfWeek, StartTime = u.StartTime ,EndTime=u.EndTime }).ToList() ?? new List<GetallScheduleVm>();

                return (true, null, getalldoctor);
            }
            catch (Exception ex)
            {
                return (false, ex.Message, new List<GetallScheduleVm>());
            }
        }
    }

    }

