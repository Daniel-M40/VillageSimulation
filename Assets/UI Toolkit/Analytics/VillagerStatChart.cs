using System;
using System.Collections.Generic;
using System.Linq;
using Charts;
using Logger;
using UI_Toolkit.Analytics.Charts;
using UI_Toolkit.Enum;
using UnityEngine;
using UnityEngine.UIElements;

namespace UI_Toolkit.Analytics
{
    public class VillagerStatChart
    {
        private VisualElement _lineChart;

        private LineGraphView _lineGraphView;

        public string csvFile;
        


        private Dictionary<string, SeriesData> GetData()
        {
            var allColumnsData = CsvDataParser.ParseAllColumns(csvFile);

            if (allColumnsData == null) return null;

            return allColumnsData.ToDictionary(
                kvp => kvp.Key,
                kvp => new SeriesData { Points = kvp.Value, Color = GetColor(kvp.Key), Visible = true }
            );
        }
        
        public LineGraphView CreateVillagerStatChart()
        {
            if (string.IsNullOrEmpty(csvFile)) return new LineGraphView();
            
            _lineGraphView = new LineGraphView
            {
                //styling
                style =
                {
                    width = new Length(100, LengthUnit.Percent),
                    height = 300
                },
                
                //data points
                Series = GetData()
            };
            
            return _lineGraphView;
        }
        
        
        private Color GetColor(string key)
        {
            return key switch
            {
                "Hunger" => Color.sandyBrown,
                "Health" => Color.red,
                "Fatigue" => Color.darkOrchid,
                "Mood" => Color.cadetBlue,
                _ => new Color(UnityEngine.Random.value, UnityEngine.Random.value, UnityEngine.Random.value)
            };
        }

        public void UpdateVillagerChart()
        {
            if (string.IsNullOrEmpty(csvFile) || _lineGraphView == null) return;

            //update only the data points
            foreach (var seriesData in GetData())
            {
                _lineGraphView.Series[seriesData.Key].Points = seriesData.Value.Points; 
            }
        }
    }
}