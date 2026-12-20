using System.Collections.Generic;
using UnityEngine;
using com.github.lhervier.ksp.shared.ugui.button;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.segmented
{
    /// <summary>
    /// Drives a segmented choice built by <see cref="SegmentedBuilder"/>: lights the chosen option, hides or shows the
    /// options, and tells through <see cref="OnSelected"/> the key the player clicks. A click does not light the option
    /// by itself: the caller lights what its model holds, with <see cref="SetSelected(string, bool)"/>.
    /// </summary>
    public class SegmentedController : MonoBehaviour
    {
        public EventData<string> OnSelected = new EventData<string>("KSPShared.UGUI.Segmented.OnSelected");

        private readonly List<KeyValuePair<string, ButtonController>> _options =
            new List<KeyValuePair<string, ButtonController>>();
        private readonly List<EventVoid.OnEvent> _handlers = new List<EventVoid.OnEvent>();
        private string _selected;

        // ============================================
        // Life cycle
        // ============================================

        public SegmentedController WithOption(string key, ButtonController button)
        {
            _options.Add(new KeyValuePair<string, ButtonController>(key, button));
            return this;
        }

        public void Start()
        {
            foreach (KeyValuePair<string, ButtonController> option in _options)
            {
                string key = option.Key;
                EventVoid.OnEvent handler = () => OnSelected.Fire(key);
                _handlers.Add(handler);
                option.Value.OnClick.Add(handler);
            }
        }

        public void OnDestroy()
        {
            for (int i = 0; i < _options.Count && i < _handlers.Count; i++)
            {
                if (_options[i].Value != null)
                {
                    _options[i].Value.OnClick.Remove(_handlers[i]);
                }
            }
            _handlers.Clear();
        }

        // ============================================
        // Public API
        // ============================================

        public string GetSelected() => _selected;

        public void SetSelected(string key)
        {
            SetSelected(key, false);
        }

        /// <summary>Lights the option <paramref name="key"/> (none when null); fires <see cref="OnSelected"/> when
        /// <paramref name="notify"/> and it changed.</summary>
        public void SetSelected(string key, bool notify)
        {
            bool changed = key != _selected;
            _selected = key;
            foreach (KeyValuePair<string, ButtonController> option in _options)
            {
                if (option.Key == key)
                {
                    option.Value.SetColors(SegmentedPalette.SelectedColor, SegmentedPalette.SelectedHoverColor,
                        SegmentedPalette.SelectedTextColor);
                }
                else
                {
                    option.Value.SetColors(SegmentedPalette.ButtonColor, SegmentedPalette.ButtonHoverColor,
                        SegmentedPalette.TextColor);
                }
            }
            if (changed && notify)
            {
                OnSelected.Fire(key);
            }
        }

        /// <summary>Shows or hides the option <paramref name="key"/>.</summary>
        public void SetOptionVisible(string key, bool visible)
        {
            foreach (KeyValuePair<string, ButtonController> option in _options)
            {
                if (option.Key == key && option.Value.gameObject.activeSelf != visible)
                {
                    option.Value.gameObject.SetActive(visible);
                }
            }
        }
    }
}
