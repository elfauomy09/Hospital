

namespace Hospital.BLL.ModelVM.Doctorschedule
{
    public class CreatScheduleVM
    {
        public DaysOfWeek DayOfWeek { get; set; }
        public TimeOnly StartTime { get; set; }
        public TimeOnly EndTime { get; set; }
    }
}
