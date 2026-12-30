using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace com.github.lhervier.ksp.shared.ugui
{
    /// <summary>
    /// A RectMask2D that can live inside another one (a text field in a scrollable view): what it holds is hidden while
    /// the two masks do not overlap, instead of being drawn unclipped, out of the window.
    /// </summary>
    public class NestedRectMask2D : RectMask2D
    {
        private readonly List<RectMask2D> _masks = new List<RectMask2D>();
        private readonly List<MaskableGraphic> _graphics = new List<MaskableGraphic>();

        public override void PerformClipping()
        {
            base.PerformClipping();

            // Masks that do not overlap have no common rect: RectMask2D then turns the clipping of its graphics off and
            // relies on hiding them, which the text of a TMP_InputField refuses (ignoreRectMaskCulling): it is drawn
            // whole, wherever it stands. Clipped to an empty rect instead, until the masks overlap again.
            MaskUtilities.GetRectMasksForClip(this, _masks);
            Clipping.FindCullAndClipWorldRect(_masks, out bool overlap);
            if (overlap || _masks.Count == 0)
            {
                return;
            }
            GetComponentsInChildren(false, _graphics);
            foreach (MaskableGraphic graphic in _graphics)
            {
                graphic.SetClipRect(Rect.zero, true);
            }
        }
    }
}
