namespace Assigment_Day2_iti.ViewModels
{
    public class ShowTraineeResultViewModel
    {
        public string TraineeName { get;  set; }
        public List<TraineeResult> traineeResults { get; set; }
    }
    public class TraineeResult
    {
        public string CourseName { get; set; }
        public int TraineeDegree { get; set; }
        public string PassOrFail { get; set; }
        public string color { get; set; }
    }
}
