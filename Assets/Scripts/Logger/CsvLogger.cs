using System;
using System.Globalization;
using System.IO;
using CsvHelper;
using Level;
using UnityEngine;

namespace Logger
{
    public class CsvLogger : IDisposable
    {
        private readonly CsvWriter _csv;
        private readonly StreamWriter _stream;
        private string _fullPath;
        
        public CsvLogger(string filename, string folder)
        {
            filename = $"{filename}.csv";
            var folderPath = Path.Combine(Application.persistentDataPath, $"BlackboardLogs/{GameConfigManager.Instance?.GetCurrentWorldName()}/{folder}");
            Directory.CreateDirectory(folderPath);

            _fullPath = Path.Combine(folderPath, filename);

            Debug.Log($"File Created: {_fullPath}");

            _stream = new StreamWriter(_fullPath);
            _csv = new CsvWriter(_stream, CultureInfo.InvariantCulture);
        }

        public void Dispose()
        {
            _csv?.Dispose();
            _stream?.Dispose();
        }

        public void WriteHeader(params string[] columnNames)
        {
            foreach (var column in columnNames)
                _csv.WriteField(column);
            _csv.NextRecord();
            _csv.Flush();
        }

        public void WriteRow(params object[] values)
        {
            foreach (var value in values)
                _csv.WriteField(value);
            _csv.NextRecord();
            _csv.Flush();
        }
        
        public string FullPath => _fullPath;
    }
}