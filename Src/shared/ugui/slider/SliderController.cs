using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using com.github.lhervier.ksp.shared.ugui.sprites;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.slider
{
    /// <summary>
    /// Drives a shared slider. Exposes the value through the OnValueChanged event and the Get/Set API.
    /// SetValue syncs from the model without re-firing the event (no feedback loop). For a slider that stands for several
    /// values, SetMarks draws a thin line at each, and SetFillVisible hides the fill, which would read as one value.
    /// </summary>
    public class SliderController : MonoBehaviour, IPointerDownHandler
    {
        /// <summary>Fired whenever the value changes because of the user (handle drag).</summary>
        public EventData<float> OnValueChanged = new EventData<float>("KSPShared.UGUI.Slider.OnValueChanged");

        /// <summary>Fired when the slider is pressed, on the track (after OnValueChanged) or on the handle, whose value
        /// a press does not change.</summary>
        public EventVoid OnPressed = new EventVoid("KSPShared.UGUI.Slider.OnPressed");

        // True during SetValue/SetRange: neutralizes the Unity event triggered by a programmatic
        // assignment, so only user-driven changes are propagated.
        private bool _suppressNotify = false;

        // ============================================
        // Life cycle
        // ============================================

        private Slider _slider;
        public SliderController WithSlider(Slider slider)
        {
            this._slider = slider;
            return this;
        }

        private Image _fill;
        public SliderController WithFill(Image fill)
        {
            this._fill = fill;
            return this;
        }

        // Where the handle slides: the marks are its children, so that each stands where the handle would.
        private RectTransform _markArea;
        public SliderController WithMarkArea(RectTransform markArea)
        {
            this._markArea = markArea;
            return this;
        }

        private readonly List<RectTransform> _marks = new List<RectTransform>();

        public void Start()
        {
            if (_slider != null)
            {
                _slider.onValueChanged.AddListener(OnSliderValueChanged);
            }
        }

        public void OnDestroy()
        {
            if (_slider != null)
            {
                _slider.onValueChanged.RemoveListener(OnSliderValueChanged);
            }
        }

        // ============================================
        // Methods bound to events
        // ============================================

        private void OnSliderValueChanged(float value)
        {
            if (_suppressNotify) return;
            OnValueChanged.Fire(value);
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            if (eventData.button == PointerEventData.InputButton.Left)
            {
                OnPressed.Fire();
            }
        }

        // ============================================
        // Public API
        // ============================================

        public float GetValue()
        {
            return _slider != null ? _slider.value : 0f;
        }

        /// <summary>Sets the value without firing OnValueChanged.</summary>
        public void SetValue(float value)
        {
            if (_slider == null) return;
            _suppressNotify = true;
            try
            {
                _slider.value = value;
            }
            finally
            {
                _suppressNotify = false;
            }
        }

        /// <summary>Redefines the bounds (clamping the value into the new range) without firing the event.</summary>
        public void SetRange(float min, float max)
        {
            if (_slider == null) return;
            _suppressNotify = true;
            try
            {
                _slider.minValue = min;
                _slider.maxValue = max;
            }
            finally
            {
                _suppressNotify = false;
            }
        }

        /// <summary>Shows or hides the fill, from the left edge to the handle.</summary>
        public void SetFillVisible(bool visible)
        {
            if (_fill != null) _fill.enabled = visible;
        }

        /// <summary>Draws a thin line at each value, behind the handle; none for null. To call after SetRange, whose
        /// bounds place them.</summary>
        public void SetMarks(IList<float> values)
        {
            if (_slider == null || _markArea == null) return;
            int count = values != null ? values.Count : 0;
            while (_marks.Count < count)
            {
                _marks.Add(NewMark());
            }
            for (int i = 0; i < _marks.Count; i++)
            {
                _marks[i].gameObject.SetActive(i < count);
                if (i < count)
                {
                    float at = Mathf.InverseLerp(_slider.minValue, _slider.maxValue, values[i]);
                    _marks[i].anchorMin = new Vector2(at, 0.5f);
                    _marks[i].anchorMax = new Vector2(at, 0.5f);
                }
            }
        }

        private RectTransform NewMark()
        {
            var go = new GameObject("Mark", typeof(RectTransform));
            go.transform.SetParent(_markArea, false);
            // Before the handle, drawn over them.
            go.transform.SetAsFirstSibling();
            var image = go.AddComponent<Image>();
            image.sprite = SpritesGlobal.FillSprite;
            image.type = Image.Type.Simple;
            image.color = SliderPalette.MarkColor;
            image.raycastTarget = false;
            var rect = go.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(SliderPalette.MarkWidth, SliderPalette.MarkHeight);
            rect.anchoredPosition = Vector2.zero;
            return rect;
        }
    }
}
