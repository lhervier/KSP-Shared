using UnityEngine;
using TMPro;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.collapsible
{
    /// <summary>
    /// Drives a section built by <see cref="CollapsibleBuilder{H, B}"/>: shows or hides its body when the chevron is
    /// clicked, and tells it through <see cref="OnExpandedChanged"/>. The caller decides what else a collapse hides (the
    /// children of a tree node).
    /// </summary>
    public class CollapsibleController : MonoBehaviour
    {
        public EventData<bool> OnExpandedChanged = new EventData<bool>("KSPShared.UGUI.Collapsible.OnExpandedChanged");

        private bool _expanded = true;

        // ============================================
        // Life cycle
        // ============================================

        private GameObject _chevron;
        private PointerHandler _chevronHandler;
        private TextMeshProUGUI _chevronLabel;
        public CollapsibleController WithChevron(GameObject chevron, PointerHandler handler, TextMeshProUGUI label)
        {
            this._chevron = chevron;
            this._chevronHandler = handler;
            this._chevronLabel = label;
            return this;
        }

        private MonoBehaviour _header;
        public CollapsibleController WithHeaderController(MonoBehaviour header)
        {
            this._header = header;
            return this;
        }

        private MonoBehaviour _body;
        public CollapsibleController WithBodyController(MonoBehaviour body)
        {
            this._body = body;
            return this;
        }

        public void Start()
        {
            if (_chevronHandler != null)
            {
                _chevronHandler.OnClick = OnChevronClicked;
            }
        }

        public void OnDestroy()
        {
            if (_chevronHandler != null)
            {
                _chevronHandler.OnClick = null;
            }
        }

        // ============================================
        // Methods bound to events
        // ============================================

        private void OnChevronClicked()
        {
            SetExpanded(!_expanded);
        }

        // ============================================
        // Public API
        // ============================================

        public MonoBehaviour GetHeaderController() => _header;
        public MonoBehaviour GetBodyController() => _body;

        public bool IsExpanded() => _expanded;

        public void SetExpanded(bool expanded)
        {
            SetExpanded(expanded, true);
        }

        /// <summary>Shows or hides the body; tells <see cref="OnExpandedChanged"/> when <paramref name="notify"/>.</summary>
        public void SetExpanded(bool expanded, bool notify)
        {
            bool changed = expanded != _expanded;
            _expanded = expanded;
            if (_body != null)
            {
                _body.gameObject.SetActive(expanded);
            }
            if (_chevronLabel != null)
            {
                _chevronLabel.text = expanded
                    ? DefaultPalette.PickGlyph("\u25BE", "\u25BC", "v")
                    : DefaultPalette.PickGlyph("\u25B8", "\u25B6", ">");
            }
            if (changed && notify)
            {
                OnExpandedChanged.Fire(expanded);
            }
        }

        /// <summary>Shows or hides the chevron, its room kept so headers stay aligned.</summary>
        public void SetChevronVisible(bool visible)
        {
            if (_chevronLabel != null)
            {
                _chevronLabel.enabled = visible;
            }
            if (_chevronHandler != null)
            {
                _chevronHandler.enabled = visible;
            }
        }
    }
}
