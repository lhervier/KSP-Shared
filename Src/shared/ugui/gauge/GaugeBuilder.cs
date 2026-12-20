using UnityEngine;
using UnityEngine.UI;
using com.github.lhervier.ksp.shared.ugui.sprites;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.gauge
{
    /// <summary>
    /// A gauge: a framed track that fills from its bottom (vertical) or its left (horizontal) end with a fraction from 0
    /// to 1, or shows a band between two fractions (a range: what a value may become), and an optional marker line across
    /// it at a fixed fraction (a target, a limit). Use it for a load, a fuel level, a progress. The fill color is the
    /// caller's, solid or a gradient along the band: it carries the meaning (fine, warning, danger, inactive).
    /// </summary>
    public class GaugeBuilder : IUGUIBuilder<GaugeController>
    {
        public enum Orientation { Vertical, Horizontal }

        // ================================================
        // Build parameters
        // ================================================

        private Transform _parent;
        public GaugeBuilder WithParent(Transform parent)
        {
            this._parent = parent;
            return this;
        }

        private string _objectName = "Gauge";
        public GaugeBuilder WithObjectName(string objectName)
        {
            this._objectName = objectName;
            return this;
        }

        private Orientation _orientation = Orientation.Vertical;
        public GaugeBuilder WithOrientation(Orientation orientation)
        {
            this._orientation = orientation;
            return this;
        }

        /// <summary>Size along the fill (length) and across it (thickness).</summary>
        private float _length = GaugePalette.Length;
        private float _thickness = GaugePalette.Thickness;
        public GaugeBuilder WithSize(float length, float thickness)
        {
            this._length = length;
            this._thickness = thickness;
            return this;
        }

        private float _value = 0f;
        public GaugeBuilder WithValue(float value)
        {
            this._value = value;
            return this;
        }

        private Color _fillColor = GaugePalette.FillColor;
        public GaugeBuilder WithFillColor(Color fillColor)
        {
            this._fillColor = fillColor;
            return this;
        }

        /// <summary>The fraction the marker line stands at; none when null.</summary>
        private float? _marker = null;
        public GaugeBuilder WithMarker(float? marker)
        {
            this._marker = marker;
            return this;
        }

        private string _tooltip = null;
        public GaugeBuilder WithTooltip(string tooltip)
        {
            this._tooltip = tooltip;
            return this;
        }

        // ================================================
        // Builder
        // ================================================

        public GaugeController Build()
        {
            bool vertical = _orientation == Orientation.Vertical;
            float width = vertical ? _thickness : _length;
            float height = vertical ? _length : _thickness;

            // Root: the framed track, with a fixed size in any layout.
            var rootGo = new GameObject(_objectName, typeof(RectTransform));
            if (_parent != null)
            {
                rootGo.transform.SetParent(_parent, false);
            }
            var le = rootGo.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = width;
            le.minHeight = le.preferredHeight = height;
            le.flexibleWidth = 0f;
            le.flexibleHeight = 0f;

            var track = rootGo.AddComponent<Image>();
            track.sprite = SpritesGlobal.Border(GaugePalette.TrackColor, GaugePalette.BorderColor, GaugePalette.BorderThickness);
            track.type = Image.Type.Sliced;
            // A raycast target only to carry a tooltip.
            track.raycastTarget = !string.IsNullOrEmpty(_tooltip);

            // Inner area: inside the border; the fill and the marker are placed in it by anchors.
            int b = GaugePalette.BorderThickness;
            var innerGo = new GameObject("Inner", typeof(RectTransform));
            innerGo.transform.SetParent(rootGo.transform, false);
            var innerRect = innerGo.GetComponent<RectTransform>();
            innerRect.anchorMin = Vector2.zero;
            innerRect.anchorMax = Vector2.one;
            innerRect.offsetMin = new Vector2(b, b);
            innerRect.offsetMax = new Vector2(-b, -b);

            // Fill: a band of the inner area, from 0 to the value, or between two values.
            var fillGo = new GameObject("Fill", typeof(RectTransform));
            fillGo.transform.SetParent(innerGo.transform, false);
            var fill = fillGo.AddComponent<Image>();
            fill.sprite = SpritesGlobal.FillSprite;
            fill.type = Image.Type.Simple;
            fill.raycastTarget = false;

            // Marker: a thin line across the track, over the fill.
            var markerGo = new GameObject("Marker", typeof(RectTransform));
            markerGo.transform.SetParent(innerGo.transform, false);
            var marker = markerGo.AddComponent<Image>();
            marker.sprite = SpritesGlobal.FillSprite;
            marker.color = GaugePalette.MarkerColor;
            marker.raycastTarget = false;

            if (!string.IsNullOrEmpty(_tooltip))
            {
                Tooltips.Attach(rootGo, _tooltip);
            }

            var controller = rootGo
                .AddComponent<GaugeController>()
                .WithFillComponent(fill)
                .WithMarkerComponent(marker, vertical);
            controller.SetValue(_value);
            controller.SetFillColor(_fillColor);
            controller.SetMarker(_marker);
            return controller;
        }
    }
}
