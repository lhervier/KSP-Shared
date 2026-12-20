using UnityEngine;
using static com.github.lhervier.ksp.shared.ugui.styles.Utils;

namespace com.github.lhervier.ksp.shared.ugui.styles
{
    /// <summary>
    /// Default colors and metrics for the shared collapsible section (CollapsibleBuilder): a chevron before the header,
    /// the body under it, and, for a node of a tree, an indent with a guide line on its left.
    /// </summary>
    public static class CollapsiblePalette
    {
        public const float ChevronWidth = 14f;
        public const int ChevronFontSize = 10;
        // Indent of one level of a tree, and where the guide line stands within it.
        public const float IndentStep = 16f;
        public const float GuideOffset = 8f;
        public const float GuideThickness = 1f;

        public static readonly Color ChevronColor = Rgb(119, 119, 119);       // #777
        public static readonly Color ChevronHoverColor = Rgb(232, 232, 232);  // #e8e8e8
        public static readonly Color GuideColor = Rgb(51, 51, 51);            // #333
    }
}
