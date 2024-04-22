namespace ControlDiesel.API.ViewModels
{
    public class OperationViewModel
    {
        public DateTime Date { get; set; }
        public int? Typeid { get; set; }
        public string TypeName { get; set; }
        public int? OperatorId { get; set; }
        public string OperatorName { get; set; }
        public int? Machid { get; set; }
        public string Machname { get; set; }
        public decimal Liters { get; set; }
        public decimal AfterCount { get; set; }
        public decimal CurrentCount { get; set; }
        public string MeasureUnit { get; set; }
        public decimal CountLiters { get; set; }
        public bool IsMainTank { get; set; }
    }
}
