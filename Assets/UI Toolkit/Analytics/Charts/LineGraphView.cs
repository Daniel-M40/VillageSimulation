using System;
using System.Collections.Generic;
using System.Linq;
using Charts;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;


//Source - https://discussions.unity.com/t/line-graph-via-ui-toolkit/1496008/2
namespace UI_Toolkit.Analytics.Charts
{
    public class LineGraphView : VisualElement
    {
        private Dictionary<string, SeriesData> _series;
        private VisualElement _legendContainer;
        public Dictionary<string, SeriesData> Series
        {
            get => _series ?? new();
            set
            {
                _series = value;
                MarkDirtyRepaint();
            }
        }

        public LineGraphView()
        {
            generateVisualContent += GenerateVisual;
            
            _legendContainer = new  VisualElement();
        }
        
        private VisualElement CreateLegendItem(string label, SeriesData data)
        {
            var container = new VisualElement
            {
                style =
                {
                    flexDirection = FlexDirection.Row,
                }
            };
    
            var colorBox = new VisualElement 
            { 
                style =
                {
                    width = 10,
                    height = 10,
                    backgroundColor = data.Color,
                } 
            };
    
            var toggle = new Toggle(label)
            {
                value = data.Visible,
                style =
                {
                    color = Color.white,
                }
            };
            
            toggle.RegisterValueChangedCallback(evt => 
            {
                data.Visible = evt.newValue;
                MarkDirtyRepaint();
            });
    
            container.Add(colorBox);
            container.Add(toggle);
            return container;
        }

        public VisualElement RebuildLegend()
        {
            _legendContainer.Clear();
            foreach (var kvp in _series)
            {
                var item = CreateLegendItem(kvp.Key, kvp.Value);
                _legendContainer.Add(item);
            }

            return _legendContainer;
        }
        
        private void GenerateVisual(MeshGenerationContext context)
        {
            if (_series.Count is 0)
                return;

            float minX = contentRect.xMin;
            float maxX = contentRect.xMax;
            float minY = contentRect.yMax;
            float maxY = contentRect.yMin;

            foreach (var kvp in Series.Where(s => s.Value.Visible))
            {
                var points = kvp.Value.Points;
                context.painter2D.BeginPath();
                
                for (int i = 0; i < points.Length; i++)
                {
                    var point = points[i];
                    float xPosition = Mathf.Lerp(minX, maxX, (float)i / points.Length);
                    float yPosition = Mathf.Lerp(minY, maxY, point.yAxis);

                    if (i == 0) { context.painter2D.MoveTo(new Vector2(xPosition, yPosition)); }
                    else { context.painter2D.LineTo(new Vector2(xPosition, yPosition)); }
                }
                
                context.painter2D.strokeColor = kvp.Value.Color;
                context.painter2D.Stroke();
            }
        }
    }
}