using UnityEngine;
using static com.github.lhervier.ksp.shared.ugui.styles.Utils;

namespace com.github.lhervier.ksp.shared.ugui.styles
{
    /// <summary>
    /// Default colors and metrics for the shared gauge (GaugeBuilder): a dark framed track filled from one end, with an
    /// optional marker line across it. Nothing is hard-coded in the builder: everything comes from here.
    /// </summary>
    public static class GaugePalette
    {
        // Size of a vertical gauge (width x height); a horizontal one swaps them.
        public const float Thickness = 14f;
        public const float Length = 44f;

        public const int BorderThickness = 1;
        // Thickness of the marker line, across the gauge.
        public const float MarkerThickness = 1f;

        public static readonly Color TrackColor = Rgb(42, 42, 42);                  // #2a2a2a
        public static readonly Color BorderColor = Rgb(56, 56, 56);                 // #383838
        public static readonly Color FillColor = DefaultPalette.AccentColor;         // accent green
        public static readonly Color MarkerColor = Rgba(232, 232, 232, 0.7f);       // light, a little see-through
    }
}
