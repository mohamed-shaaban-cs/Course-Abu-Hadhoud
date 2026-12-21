using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Event_Log_Example
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string SourceName = "MyPrograme";

            //Create event Source if it does not Exist.
            if(!EventLog.SourceExists(SourceName))
            {
                EventLog.CreateEventSource(SourceName, "Application");
                Console.WriteLine("Event Source Created Successfully.");
            }
            //Log an Information event
            EventLog.WriteEntry(SourceName, "This is my Information :) ",EventLogEntryType.Information);
            //Log an Warning event
            EventLog.WriteEntry(SourceName, "This is my Warning ;) ",EventLogEntryType.Warning);
            //Log an Erorr event
            EventLog.WriteEntry(SourceName, "This is my Error :( ",EventLogEntryType.Error);

            Console.WriteLine("Event Written to the log.");


        }
    }
}
