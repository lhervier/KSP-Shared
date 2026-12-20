using UnityEngine;
using UnityEngine.UI;
using TMPro;
using com.github.lhervier.ksp.shared.ugui.sprites;
using com.github.lhervier.ksp.shared.ugui.styles;

namespace com.github.lhervier.ksp.shared.ugui.collapsible
{
    /// <summary>
    /// A collapsible section: a header row led by a chevron, and a body under it that the chevron shows or hides. The
    /// header and the body are built by the caller's own builders. Given a depth, the section is indented as a node of a
    /// tree, with a guide line on its left; the nodes of a tree are laid one after the other in a vertical layout, a
    /// child after its parent, and the caller hides a collapsed node's children itself.
    /// </summary>
    /// <typeparam name="H">The header's controller.</typeparam>
    /// <typeparam name="B">The body's controller.</typeparam>
    public class CollapsibleBuilder<H, B> : IUGUIBuilder<CollapsibleController>
        where H : MonoBehaviour
        where B : MonoBehaviour
    {
        // ================================================
        // Build parameters
        // ================================================

        private Transform _parent;
        public CollapsibleBuilder<H, B> WithParent(Transform parent)
        {
            this._parent = parent;
            return this;
        }

        private string _objectName = "Collapsible";
        public CollapsibleBuilder<H, B> WithObjectName(string objectName)
        {
            this._objectName = objectName;
            return this;
        }

        private IUGUIBuilder<H> _headerBuilder;
        public CollapsibleBuilder<H, B> WithHeaderBuilder(IUGUIBuilder<H> headerBuilder)
        {
            this._headerBuilder = headerBuilder;
            return this;
        }

        /// <summary>The body; none when null (the chevron is then hidden).</summary>
        private IUGUIBuilder<B> _bodyBuilder;
        public CollapsibleBuilder<H, B> WithBodyBuilder(IUGUIBuilder<B> bodyBuilder)
        {
            this._bodyBuilder = bodyBuilder;
            return this;
        }

        private bool _expanded = true;
        public CollapsibleBuilder<H, B> WithExpandedState(bool expanded)
        {
            this._expanded = expanded;
            return this;
        }

        /// <summary>Whether the chevron shows, whatever the body: a tree node without children may have no use for it.</summary>
        private bool? _chevronVisible = null;
        public CollapsibleBuilder<H, B> WithChevronVisible(bool visible)
        {
            this._chevronVisible = visible;
            return this;
        }

        /// <summary>The depth of the node in a tree: 0 for a root, no indent nor guide line.</summary>
        private int _depth = 0;
        public CollapsibleBuilder<H, B> WithDepth(int depth)
        {
            this._depth = Mathf.Max(0, depth);
            return this;
        }

        // ================================================
        // Builder
        // ================================================

        public CollapsibleController Build()
        {
            float indent = _depth * CollapsiblePalette.IndentStep;

            // Root: the indent on the left, then a column with the header row and the body.
            var rootGo = new GameObject(_objectName, typeof(RectTransform));
            if (_parent != null)
            {
                rootGo.transform.SetParent(_parent, false);
            }
            var rootLayout = rootGo.AddComponent<VerticalLayoutGroup>();
            rootLayout.padding = new RectOffset(Mathf.RoundToInt(indent), 0, 0, 0);
            rootLayout.spacing = 0f;
            rootLayout.childAlignment = TextAnchor.UpperLeft;
            rootLayout.childControlWidth = true;
            rootLayout.childControlHeight = true;
            rootLayout.childForceExpandWidth = true;
            rootLayout.childForceExpandHeight = false;

            // Guide line, out of the layout, down the whole height of the node.
            if (_depth > 0)
            {
                var guideGo = new GameObject("Guide", typeof(RectTransform));
                guideGo.transform.SetParent(rootGo.transform, false);
                guideGo.AddComponent<LayoutElement>().ignoreLayout = true;
                var guideRect = guideGo.GetComponent<RectTransform>();
                guideRect.anchorMin = new Vector2(0f, 0f);
                guideRect.anchorMax = new Vector2(0f, 1f);
                guideRect.pivot = new Vector2(0f, 0.5f);
                float x = indent - CollapsiblePalette.GuideOffset;
                guideRect.offsetMin = new Vector2(x, 0f);
                guideRect.offsetMax = new Vector2(x + CollapsiblePalette.GuideThickness, 0f);
                var guide = guideGo.AddComponent<Image>();
                guide.sprite = SpritesGlobal.FillSprite;
                guide.color = CollapsiblePalette.GuideColor;
                guide.raycastTarget = false;
            }

            // Header row: chevron, then the caller's header stretched over the rest.
            var rowGo = new GameObject("HeaderRow", typeof(RectTransform));
            rowGo.transform.SetParent(rootGo.transform, false);
            var rowLayout = rowGo.AddComponent<HorizontalLayoutGroup>();
            rowLayout.padding = new RectOffset(0, 0, 0, 0);
            rowLayout.spacing = 0f;
            rowLayout.childAlignment = TextAnchor.UpperLeft;
            rowLayout.childControlWidth = true;
            rowLayout.childControlHeight = true;
            rowLayout.childForceExpandWidth = false;
            rowLayout.childForceExpandHeight = true;

            PointerHandler chevronHandler;
            TextMeshProUGUI chevronLabel;
            GameObject chevronGo = BuildChevron(rowGo, out chevronHandler, out chevronLabel);

            H header = _headerBuilder != null ? _headerBuilder.Build() : null;
            if (header != null)
            {
                header.transform.SetParent(rowGo.transform, false);
                var headerLe = header.gameObject.GetComponent<LayoutElement>() ?? header.gameObject.AddComponent<LayoutElement>();
                headerLe.flexibleWidth = 1f;
            }

            B body = _bodyBuilder != null ? _bodyBuilder.Build() : null;
            if (body != null)
            {
                body.transform.SetParent(rootGo.transform, false);
            }

            var controller = rootGo
                .AddComponent<CollapsibleController>()
                .WithChevron(chevronGo, chevronHandler, chevronLabel)
                .WithHeaderController(header)
                .WithBodyController(body);
            controller.SetChevronVisible(_chevronVisible ?? body != null);
            controller.SetExpanded(_expanded, false);
            return controller;
        }

        private GameObject BuildChevron(GameObject rowGo, out PointerHandler handler, out TextMeshProUGUI label)
        {
            var go = new GameObject("Chevron", typeof(RectTransform));
            go.transform.SetParent(rowGo.transform, false);
            var le = go.AddComponent<LayoutElement>();
            le.minWidth = le.preferredWidth = CollapsiblePalette.ChevronWidth;
            le.flexibleWidth = 0f;

            // Clear background: the raycast surface of the click.
            var bg = go.AddComponent<Image>();
            bg.sprite = SpritesGlobal.FillSprite;
            bg.color = Color.clear;
            bg.raycastTarget = true;

            var labelGo = new GameObject("Label", typeof(RectTransform));
            labelGo.transform.SetParent(go.transform, false);
            var labelRect = labelGo.GetComponent<RectTransform>();
            labelRect.anchorMin = new Vector2(0f, 1f);
            labelRect.anchorMax = new Vector2(1f, 1f);
            labelRect.pivot = new Vector2(0.5f, 1f);
            labelRect.sizeDelta = new Vector2(0f, 22f);
            label = UGUILabels.AddLabel(labelGo);
            label.fontSize = CollapsiblePalette.ChevronFontSize;
            label.color = CollapsiblePalette.ChevronColor;
            label.alignment = TextAlignmentOptions.Center;
            label.raycastTarget = false;
            // UGUILabels.AddLabel resets the size (TextMeshProUGUI's own default): set it again.
            labelRect.sizeDelta = new Vector2(0f, 22f);

            handler = go.AddComponent<PointerHandler>();
            TextMeshProUGUI l = label;
            handler.OnEnter = () => l.color = CollapsiblePalette.ChevronHoverColor;
            handler.OnExit = () => l.color = CollapsiblePalette.ChevronColor;
            return go;
        }
    }
}
