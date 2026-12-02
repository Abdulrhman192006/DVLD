using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


public class clsLogging
{

    public interface Ilogger
    {
        void LogError(Exception ex, string message);
        void LogWaring(string message);
        void LogInformation(string message);

    }


    public class EventViewerLogger : Ilogger
    {
        static string _SourceName;

        public static void InilizeEventLogSource(string SourceName)
        {
            _SourceName = SourceName;
            if (!EventLog.SourceExists(SourceName))
                EventLog.CreateEventSource(SourceName, "Application");
        }

        public void LogError(Exception ex, string message)
        {
            EventLog.WriteEntry(_SourceName, $"{message} \n\n {ex}", EventLogEntryType.Error);

        }

        public void LogWaring(string message)

        {
            EventLog.WriteEntry(_SourceName, $"{message}", EventLogEntryType.Warning);

        }

        public void LogInformation(string message)

        {
            EventLog.WriteEntry(_SourceName, $"{message}", EventLogEntryType.Information);

        }
    }

}

