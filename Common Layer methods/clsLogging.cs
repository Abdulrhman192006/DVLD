using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD_Project.Golbal_Functions
{
    internal class clsLogging
    {

       public interface Ilogger
        {
            void LogError(Exception ex, string message);
            void LogWaring(string message);
            void LogInformation(string message);

        }


        public class EventViewerLogger : Ilogger
        {
            string SourceName = "DVLD Log";
            public void LogError(Exception ex, string message)
            {
                EventLog.WriteEntry(SourceName, $"{message} \n\n {ex}", EventLogEntryType.Error);

            }

            public void LogWaring(string message)

            {
                EventLog.WriteEntry(SourceName, $"{message}", EventLogEntryType.Warning);

            }

            public void LogInformation(string message)

            {
                EventLog.WriteEntry(SourceName, $"{message}", EventLogEntryType.Information);

            }
        }

    }
}
