namespace Assigment_Day2_iti.ViewModels
{
    public class ShowCourseResultViewModel
    {
        public string CourseName { get; set; }
        //public int Count { get; set; }
        public int MinDegree { get; set; } = 50;
        public List<CourseResultTrainee>? CourseTrainee { get; set; } 
    }
    public class CourseResultTrainee
    {
        public string TraineeName { get; set; }
        public int TraineeDegree { get; set; }
        public string PassOrFail { get; set; }
        public string color { get; set; }
    }
   
}
