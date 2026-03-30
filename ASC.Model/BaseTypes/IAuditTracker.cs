namespace ASC.Model.BaseTypes
{
    public interface IAuditTracker
    {
        DateTime CreatedDate { get; set; }
        DateTime UpdatedDate { get; set; }
        string? CreatedBy { get; set; }
        string? UpdatedBy { get; set; }
    }
}