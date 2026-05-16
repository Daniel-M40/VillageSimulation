using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Charts;
using CsvHelper;

namespace Logger
{
    public static class CsvDataParser
    {
        public static string[] GetHeaders(string csvPath)
        {
            var fs = new FileStream(csvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(fs);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            
            csv.Read();
            csv.ReadHeader();
            return csv.HeaderRecord;
        }
        
        public static DataPoint[] ParseColumn(string csvPath, string columnName, int maxPoints = 500)
        {
            var fs = new FileStream(csvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(fs);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            
            csv.Read();
            csv.ReadHeader();
            
            var rawValues = new List<float>();
            
            
            while (csv.Read())
            {
                if (csv.TryGetField<float>(columnName, out var val))
                    rawValues.Add(val);
            }
            
            if (rawValues.Count <= 0) return null;
            
            // Rolling window - take last N points
            var windowed = rawValues.Skip(Math.Max(0, rawValues.Count - maxPoints)).ToArray();
            
            // Normalise to 0-1
            float min = windowed.Min();
            float max = windowed.Max();
            float range = max - min;
            
            var points = new DataPoint[windowed.Length];
            for (int i = 0; i < windowed.Length; i++)
            {
                points[i].yAxis = range > 0 ? (windowed[i] - min) / range : 0.5f;
            }
            
            return points;
        }
        
        public static Dictionary<string, DataPoint[]> ParseAllColumns(string csvPath, int maxPoints = 500)
        {
            var fs = new FileStream(csvPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
            using var reader = new StreamReader(fs);
            using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
            
            csv.Read();
            csv.ReadHeader();
            var headers = csv.HeaderRecord.Where(h => h != "time" && h != "Time").ToArray();
            
            // Read all data into memory first
            var columnData = headers.ToDictionary(h => h, _ => new List<float>());
            
            while (csv.Read())
            {
                foreach (var header in headers)
                {
                    if (csv.TryGetField<float>(header, out var val))
                        columnData[header].Add(val);
                }
            }
            
            if (columnData.Count <= 0) return null;
            
            // Convert to normalised DataPoints per column
            var result = new Dictionary<string, DataPoint[]>();
            foreach (var kvp in columnData)
            {
                var windowed = kvp.Value.Skip(Math.Max(0, kvp.Value.Count - maxPoints)).ToArray();
                
                if (windowed.Length <= 0) continue;
                
                float min = windowed.Min();
                float max = windowed.Max();
                float range = max - min;
                
                var points = new DataPoint[windowed.Length];
                for (int i = 0; i < windowed.Length; i++)
                {
                    points[i].yAxis = range > 0 ? (windowed[i] - min) / range : 0.5f;
                }
                result[kvp.Key] = points;
            }
            
            return result;
        }
    }
}