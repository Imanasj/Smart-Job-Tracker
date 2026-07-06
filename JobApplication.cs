using System;

namespace SmartJobTracker
{
    public class JobApplication
    {
        public static readonly string[] Statuses =
            { "Applied", "Interview", "Offer", "Rejected" };

        public int      ApplicationId { get; set; }
        public string   CompanyName   { get; set; }
        public string   JobTitle      { get; set; }
        public DateTime DateApplied   { get; set; }
        public string   Status        { get; set; }
        public string   Notes         { get; set; }
        public int      UserId        { get; set; }

        public JobApplication() { }

        public void UpdateStatus(string newStatus)
        {
            Status = newStatus;
        }

        public string GetSummary()
        {
            return CompanyName + " | " + JobTitle + " | " + Status;
        }

        public override string ToString()
        {
            return GetSummary();
        }
    }
}
