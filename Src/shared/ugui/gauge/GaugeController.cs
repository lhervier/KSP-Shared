using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.gauge
{
    /// <summary>
    /// Drives a gauge built by <see cref="GaugeBuilder"/>: its fill, from the origin to a value or as a band between two
    /// values, its color, solid or a gradient along the band, and its marker. Holds no event: a gauge only shows.
    /// </summary>
    public class GaugeController : MonoBehaviour
    {
        /// <summary>Two-pixel textures, one per pair of colors: stretched with bilinear filtering, a gradient.</summary>
        private static readonly Dictionary<string, Sprite> Gradients = new Dictionary<string, Sprite>();

        private float _low;
        private float _high;

        // ============================================
        // Life cycle
        // ============================================

        private Image _fill;
        public GaugeController WithFillComponent(Image fill)
        {
            this._fill = fill;
            return this;
        }

        private Image _marker;
        private bool _vertical = true;
        public GaugeController WithMarkerComponent(Image marker, bool vertical)
        {
            this._marker = marker;
            this._vertical = vertical;
            return this;
        }

        // ============================================
        // Public API
        // ============================================

        /// <summary>The top of the fill, clamped to [0, 1].</summary>
        public float GetValue() => _high;

        /// <summary>The bottom of the fill: 0 unless a band is shown.</summary>
        public float GetLow() => _low;

        /// <summary>Fills the track from its origin to <paramref name="value"/>.</summary>
        public void SetValue(float value)
        {
            SetBand(0f, value);
        }

        /// <summary>Fills the track between <paramref name="low"/> and <paramref name="high"/> only, both within [0, 1].
        /// </summary>
        public void SetBand(float low, float high)
        {
            _low = Mathf.Clamp01(Mathf.Min(low, high));
            _high = Mathf.Clamp01(Mathf.Max(low, high));
            if (_fill == null)
            {
                return;
            }
            var rect = _fill.rectTransform;
            rect.anchorMin = _vertical ? new Vector2(0f, _low) : new Vector2(_low, 0f);
            rect.anchorMax = _vertical ? new Vector2(1f, _high) : new Vector2(_high, 1f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
            _fill.enabled = _high > _low;
        }

        /// <summary>Fills with one color.</summary>
        public void SetFillColor(Color color)
        {
            if (_fill == null)
            {
                return;
            }
            _fill.sprite = sprites.SpritesGlobal.FillSprite;
            _fill.color = color;
        }

        /// <summary>
        /// Fills with a gradient, <paramref name="lowColor"/> at the low end of the fill and <paramref name="highColor"/> at
        /// its high end.
        /// </summary>
        public void SetFillGradient(Color lowColor, Color highColor)
        {
            if (_fill == null)
            {
                return;
            }
            _fill.sprite = Gradient(lowColor, highColor, _vertical);
            _fill.color = Color.white;
        }

        /// <summary>Puts the marker line at <paramref name="fraction"/> of the track, or hides it when null.</summary>
        public void SetMarker(float? fraction)
        {
            if (_marker == null)
            {
                return;
            }
            _marker.gameObject.SetActive(fraction.HasValue);
            if (!fraction.HasValue)
            {
                return;
            }
            float f = Mathf.Clamp01(fraction.Value);
            float half = GaugePalette.MarkerThickness / 2f;
            var rect = _marker.rectTransform;
            if (_vertical)
            {
                rect.anchorMin = new Vector2(0f, f);
                rect.anchorMax = new Vector2(1f, f);
                rect.offsetMin = new Vector2(0f, -half);
                rect.offsetMax = new Vector2(0f, half);
            }
            else
            {
                rect.anchorMin = new Vector2(f, 0f);
                rect.anchorMax = new Vector2(f, 1f);
                rect.offsetMin = new Vector2(-half, 0f);
                rect.offsetMax = new Vector2(half, 0f);
            }
        }

        // ============================================
        // Internal helpers
        // ============================================

        private static Sprite Gradient(Color low, Color high, bool vertical)
        {
            string key = $"{low}|{high}|{vertical}";
            Sprite sprite;
            if (Gradients.TryGetValue(key, out sprite) && sprite != null)
            {
                return sprite;
            }
            int w = vertical ? 1 : 2, h = vertical ? 2 : 1;
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.SetPixel(0, 0, low);
            tex.SetPixel(w - 1, h - 1, high);
            tex.Apply();
            tex.hideFlags = HideFlags.HideAndDontSave;
            // The sprite covers the two pixel centres only, so the gradient runs from one end to the other.
            Rect rect = vertical ? new Rect(0f, 0.5f, 1f, 1f) : new Rect(0.5f, 0f, 1f, 1f);
            sprite = Sprite.Create(tex, rect, new Vector2(0.5f, 0.5f), 100f);
            sprite.hideFlags = HideFlags.HideAndDontSave;
            Gradients[key] = sprite;
            return sprite;
        }
    }
}
