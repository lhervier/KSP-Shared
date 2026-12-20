using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.button
{
    public class ButtonController : MonoBehaviour
    {
        private const float DisabledAlpha = 0.25f;
        
        // Text color of the button when at rest.
        // This value is captured at initialization, and used when changing the interactable state.
        private Color _restingTextColor = ButtonPalette.ButtonTextColor;
        
        public EventVoid OnClick = new EventVoid("KSPShared.UGUI.Button.OnClick");

        // =====================================================
        // Life cycle
        // =====================================================

        private TextMeshProUGUI _label;
        public ButtonController WithLabelComponent(TextMeshProUGUI label)
        {
            this._label = label;
            return this;
        }

        private Button _button;
        public ButtonController WithButtonComponent(Button button)
        {
            this._button = button;
            return this;
        }

        private CanvasGroup _canvasGroup;
        public ButtonController WithCanvasGroup(CanvasGroup canvasGroup)
        {
            this._canvasGroup = canvasGroup;
            return this;
        }

        private bool _interactable = true;
        public ButtonController WithInteractableState(bool interactable)
        {
            this._interactable = interactable;
            return this;
        }

        public void Start()
        {
            if( this._button != null )
            {
                _button.onClick.AddListener(_OnClick);
            }
            this.SetInteractable(_interactable);
            if (_label != null)
            {
                this._restingTextColor = _label.color;
            }
        }

        public void OnDestroy()
        {
            if( this._button != null )
            {
                _button.onClick.RemoveListener(_OnClick);
            }
        }

        private void _OnClick()
        {
            OnClick.Fire();
        }

        // ============================================
        // Public API
        // ============================================

        public void SetLabel(string text)
        {
            if (_label == null) return;
            _label.text = text;
        }

        public bool IsInteractable()
        {
            return _button != null && _button.interactable;
        }

        public void SetInteractable(bool interactable)
        {
            if (_button != null) _button.interactable = interactable;
            if (_canvasGroup != null)
            {
                _canvasGroup.alpha = interactable ? 1f : DisabledAlpha;
                _canvasGroup.blocksRaycasts = interactable;
                _canvasGroup.interactable = interactable;
            }
            // Reset to the resting color in case the label was left in the "hover white" state when disabled.
            if (_label != null) _label.color = _restingTextColor;
        }

        /// <summary>
        /// Changes the button's colors after it is built: its background at rest and hovered, and its text. Use it for a
        /// button that shows a state (a choice lit while it holds).
        /// </summary>
        public void SetColors(Color backgroundColor, Color hoverColor, Color textColor)
        {
            if (_button != null)
            {
                var colors = _button.colors;
                if (colors.normalColor == backgroundColor && colors.highlightedColor == hoverColor &&
                    _restingTextColor == textColor)
                {
                    return;
                }
                colors.normalColor = backgroundColor;
                colors.highlightedColor = hoverColor;
                colors.pressedColor = backgroundColor;
                colors.selectedColor = backgroundColor;
                colors.disabledColor = backgroundColor;
                _button.colors = colors;
                if (_button.targetGraphic != null)
                {
                    _button.targetGraphic.CrossFadeColor(backgroundColor, 0f, true, true);
                }
            }
            _restingTextColor = textColor;
            if (_label != null) _label.color = textColor;
        }
    }
}