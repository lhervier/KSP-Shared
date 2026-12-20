using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using com.github.lhervier.ksp.shared.ugui.button;
using com.github.lhervier.ksp.shared.ugui.sprites;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.segmented
{
    /// <summary>
    /// A segmented choice: a framed row of text buttons, one choice among several, the chosen one lit. Each option has a
    /// key the caller reads back, a label and an optional tooltip; the caller may hide the options that make no sense.
    /// </summary>
    public class SegmentedBuilder : IUGUIBuilder<SegmentedController>
    {
        private struct Option
        {
            public string Key;
            public string Label;
            public string Tooltip;
        }

        // ================================================
        // Build parameters
        // ================================================

        private Transform _parent;
        public SegmentedBuilder WithParent(Transform parent)
        {
            this._parent = parent;
            return this;
        }

        private string _objectName = "Segmented";
        public SegmentedBuilder WithObjectName(string objectName)
        {
            this._objectName = objectName;
            return this;
        }

        private readonly List<Option> _options = new List<Option>();
        public SegmentedBuilder WithOption(string key, string label, string tooltip = null)
        {
            this._options.Add(new Option { Key = key, Label = label, Tooltip = tooltip });
            return this;
        }

        private string _selected;
        public SegmentedBuilder WithSelected(string key)
        {
            this._selected = key;
            return this;
        }

        private string _tooltip;
        /// <summary>A tooltip on the whole row, saying what the choice is about.</summary>
        public SegmentedBuilder WithTooltip(string tooltip)
        {
            this._tooltip = tooltip;
            return this;
        }

        // ================================================
        // Builder
        // ================================================

        public SegmentedController Build()
        {
            int b = SegmentedPalette.BorderThickness;
            var rootGo = new GameObject(_objectName, typeof(RectTransform));
            if (_parent != null)
            {
                rootGo.transform.SetParent(_parent, false);
            }
            // The frame's color shows through the one-pixel gaps between the buttons.
            var frame = rootGo.AddComponent<Image>();
            frame.sprite = SpritesGlobal.FillSprite;
            frame.color = SegmentedPalette.BorderColor;
            frame.raycastTarget = !string.IsNullOrEmpty(_tooltip);
            var layout = rootGo.AddComponent<HorizontalLayoutGroup>();
            layout.padding = new RectOffset(b, b, b, b);
            layout.spacing = b;
            layout.childAlignment = TextAnchor.MiddleLeft;
            layout.childControlWidth = true;
            layout.childControlHeight = true;
            layout.childForceExpandWidth = false;
            layout.childForceExpandHeight = true;
            var le = rootGo.AddComponent<LayoutElement>();
            le.minHeight = le.preferredHeight = SegmentedPalette.Height;
            le.flexibleWidth = 0f;
            if (!string.IsNullOrEmpty(_tooltip))
            {
                Tooltips.Attach(rootGo, _tooltip);
            }

            var controller = rootGo.AddComponent<SegmentedController>();
            foreach (Option option in _options)
            {
                ButtonController button = new ButtonBuilder()
                    .WithObjectName("Option." + option.Key)
                    .WithLabel(option.Label)
                    .WithSize(SegmentedPalette.Height - 2 * b)
                    .WithFontSize(SegmentedPalette.FontSize)
                    .WithAutoWidth(SegmentedPalette.PaddingH)
                    .WithBackgroundColor(SegmentedPalette.ButtonColor)
                    .WithHoverColor(SegmentedPalette.ButtonHoverColor)
                    .WithTextColor(SegmentedPalette.TextColor)
                    .Build();
                button.transform.SetParent(rootGo.transform, false);
                if (!string.IsNullOrEmpty(option.Tooltip))
                {
                    Tooltips.Attach(button.gameObject, option.Tooltip);
                }
                controller.WithOption(option.Key, button);
            }
            controller.SetSelected(_selected, false);
            return controller;
        }
    }
}
