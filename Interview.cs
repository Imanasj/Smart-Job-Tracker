using System;

namespace SmartJobTracker
{
    public class Interview
    {
        public static readonly string[] Types =
            { "Phone Screen", "Video Call", "On-Site", "Technical", "HR Round", "Final Round" };

        public int      InterviewId     { get; set; }
        public int      ApplicationId   { get; set; }
        public DateTime InterviewDate   { get; set; }
        public string   InterviewType   { get; set; }
        public string   Notes           { get; set; }

        // For display convenience (JOIN from Applications)
        public string   CompanyName     { get; set; }
        public string   JobTitle        { get; set; }

        public Interview() { }

        public string GetScheduleSummary()
        {
            return CompanyName + " — " + InterviewType + " on "
                   + InterviewDate.ToString("MMM dd, yyyy h:mm tt");
        }

        public override string ToString()
        {
            return GetScheduleSummary();
        }
    }
}
