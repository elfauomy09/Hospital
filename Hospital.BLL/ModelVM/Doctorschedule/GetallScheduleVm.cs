

namespace Hospital.BLL.ModelVM.Doctorschedule
{
    public class GetallScheduleVm
    {
        public string DoctorScheduleId { get; set; }
        public DaysOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
        public bool IsAvailable { get; set; }
    }
}
