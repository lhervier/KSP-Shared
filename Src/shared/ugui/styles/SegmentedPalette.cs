using UnityEngine;
using static com.github.lhervier.ksp.shared.ugui.styles.Utils;

namespace com.github.lhervier.ksp.shared.ugui.styles
{
    /// <summary>
    /// Default colors and metrics for the shared segmented choice (SegmentedBuilder): a framed row of text buttons, one of
    /// them lit, the frame showing as a thin line between them.
    /// </summary>
    public static class SegmentedPalette
    {
        public const float Height = 18f;
        public const int FontSize = 10;
        public const float PaddingH = 7f;
        public const int BorderThickness = 1;

        public static readonly Color BorderColor = Rgb(56, 56, 56);                // #383838, also between the buttons
        public static readonly Color ButtonColor = Rgb(42, 42, 42);                // #2a2a2a
        public static readonly Color ButtonHoverColor = Rgb(56, 56, 56);           // #383838
        public static readonly Color TextColor = Rgb(187, 187, 187);               // #bbb
        public static readonly Color SelectedColor = Rgb(56, 63, 46);              // accent at 14 % over #2a2a2a
        public static readonly Color SelectedHoverColor = Rgb(66, 78, 50);
        public static readonly Color SelectedTextColor = DefaultPalette.AccentColor;
    }
}
