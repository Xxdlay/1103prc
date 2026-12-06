using System;
using System.IO;

namespace Homework
{
    internal class FileLogger
    {
        private string _filePath;

        public FileLogger(string filePath)
        {
            _filePath = filePath;
        }

        private void WriteLog(string message)
        {
            string line = $"[{DateTime.Now}] {message}";
            Console.WriteLine(line);
            File.AppendAllText(_filePath, line + Environment.NewLine);
        }

        public void OnItemAdded(string info)
        {
            WriteLog(info);
        }

        public void OnItemRemoved(string info)
        {
            WriteLog(info);
        }

        public void OnItemUpdated(string info)
        {
            WriteLog(info);
        }
    }
}