using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.IO;
using System.Threading.Tasks;

namespace Battle_Simulator
{
    /// <summary>
    /// Handles writing time-stamped combat events to battle_log.txt, with exception handling for file I/O errors.
    /// </summary>
    public static class BattleLogger
    {
        private static readonly string LogPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "battle_log.txt");

        public static void Log(string message)
        {
            try
            {
                string logEntry = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss} - {message}{Environment.NewLine}";
                // Append time-stamped entry without overwriting existing log content
                File.AppendAllText(LogPath, logEntry);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error writing to battle log: {ex.Message}");
            }
        }
    }
}
