using System.Text;

namespace ProjDAL.Classes
{
    public class Log
    {
        private static readonly object sync = new ();

        public static void Write(string textLog)
        {
            string pathToLog = Path.Combine(AppDomain.CurrentDomain.BaseDirectory,
                "Log");

            if (!Directory.Exists(pathToLog))
            {
                Directory.CreateDirectory(pathToLog);
            }

            string filename = Path.Combine(pathToLog, string.Format("{0}_{1:dd.MM.yyy}.log",
                AppDomain.CurrentDomain.FriendlyName, DateTime.Now));

            string fullText = string.Format("[{0:dd.MM.yyy HH:mm:ss.fff}] {1}\r\n",
                DateTime.Now, textLog);

            lock (sync)
            {
                File.AppendAllText(filename, fullText, Encoding.UTF8);
            }
        }
    }
}