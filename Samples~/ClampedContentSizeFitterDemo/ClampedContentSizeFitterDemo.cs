using System;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace MUD.Modules.ClampedContentSizeFitter.Samples
{
    public class ClampedContentSizeFitterDemo : MonoBehaviour
    {
        [Serializable]
        private class DemoCase
        {
            public string title;
            [TextArea(2, 6)] public string description;
            public ContentSizeFitter.FitMode horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            public ContentSizeFitter.FitMode verticalFit = ContentSizeFitter.FitMode.Unconstrained;
            public float minWidth = -1;
            public float maxWidth = -1;
            public float minHeight = -1;
            public float maxHeight = -1;
            public int defaultContent;
        }

        [Serializable]
        private class RangeBox
        {
            public RectTransform root;
            public Image image;
            public TMP_Text label;
        }

        [Serializable]
        private class ComparisonArea
        {
            public RectTransform contentPanel;
            public TMP_Text label;
            public TMP_Text info;
            public TMP_Text overflowLabel;
            public Outline contentOutline;
            public LayoutElement labelLayoutElement;
            public ContentSizeFitter fitter;
            public bool isClamped;
            public RectTransform rangeArea;
            public RangeBox minBox = new RangeBox();
            public RangeBox maxBox = new RangeBox();
        }

        [Header("Navigation")]
        [SerializeField] private Button[] navButtons;
        [SerializeField] private TMP_Text caseTitle;
        [SerializeField] private TMP_Text caseDescription;
        [SerializeField] private TMP_Text statsText;

        [Header("Content")]
        [SerializeField] private Button[] contentButtons;
        [SerializeField] private TMP_Text pageTitle;
        [SerializeField] private TMP_Text pageDescription;

        [Header("Comparison")]
        [SerializeField] private ComparisonArea left = new ComparisonArea();
        [SerializeField] private ComparisonArea right = new ComparisonArea();

        [Header("Parameter Controls")]
        [SerializeField] private Button[] hFitButtons; // Unconstrained, Min, Preferred
        [SerializeField] private Button[] vFitButtons;
        [SerializeField] private Button minWOff;
        [SerializeField] private Button minWMinus;
        [SerializeField] private Button minWPlus;
        [SerializeField] private TMP_Text minWValue;
        [SerializeField] private Button maxWOff;
        [SerializeField] private Button maxWMinus;
        [SerializeField] private Button maxWPlus;
        [SerializeField] private TMP_Text maxWValue;
        [SerializeField] private Button minHOff;
        [SerializeField] private Button minHMinus;
        [SerializeField] private Button minHPlus;
        [SerializeField] private TMP_Text minHValue;
        [SerializeField] private Button maxHOff;
        [SerializeField] private Button maxHMinus;
        [SerializeField] private Button maxHPlus;
        [SerializeField] private TMP_Text maxHValue;

        [Header("Style - Radix Slate + Grass")]
        [SerializeField] private Color normalInfoColor = new Color(0.408f, 0.439f, 0.463f, 1f); // slate11
        [SerializeField] private Color hitInfoColor = new Color(0.80f, 0.36f, 0.18f, 1f); // orange
        [SerializeField] private Color normalOutline = new Color(0.875f, 0.890f, 0.902f, 1f); // slate6
        [SerializeField] private Color hitOutline = new Color(0.80f, 0.36f, 0.18f, 0.75f);
        [SerializeField] private Color navSelected = new Color(0.275f, 0.655f, 0.345f, 1f); // grass9 #46A758
        [SerializeField] private Color navNormal = new Color(0.973f, 0.976f, 0.980f, 1f); // slate2
        [SerializeField] private Color navSelectedText = Color.white;
        [SerializeField] private Color navNormalText = new Color(0.067f, 0.094f, 0.110f, 1f); // slate12
        [SerializeField] private Color controlSelected = new Color(0.275f, 0.655f, 0.345f, 1f); // grass9
        [SerializeField] private Color controlNormal = new Color(0.945f, 0.953f, 0.961f, 1f); // slate3
        [SerializeField] private Color controlSelectedText = Color.white;
        [SerializeField] private Color controlNormalText = new Color(0.067f, 0.094f, 0.110f, 1f);
        [SerializeField] private Color boundLineColor = new Color(0.275f, 0.655f, 0.345f, 0.55f); // grass9
        [SerializeField] private Color boundLabelColor = new Color(0.165f, 0.494f, 0.231f, 1f); // grass11 #2A7E3B


        private static readonly string[] ContentValues =
        {
            "Hi",
            "Medium text\nLine 2\nLine 3\nLine 4",
            "A very very long single line for horizontal boundary testing\nLine 2\nLine 3\nLine 4\nLine 5\nLine 6\nLine 7\nLine 8"
        };

        private readonly DemoCase[] _cases =
        {
            new DemoCase{ title="H / Min Width", description="Horizontal min boundary only.\n\nSwitch Small → Large: CSF shrinks below min; CCSF stops at minWidth.", horizontalFit=ContentSizeFitter.FitMode.PreferredSize, verticalFit=ContentSizeFitter.FitMode.Unconstrained, minWidth=200, defaultContent=0 },
            new DemoCase{ title="H / Max Width", description="Horizontal max boundary only.\n\nSwitch Small → Large: CSF keeps growing; CCSF stops at maxWidth.", horizontalFit=ContentSizeFitter.FitMode.PreferredSize, verticalFit=ContentSizeFitter.FitMode.Unconstrained, maxWidth=200, defaultContent=2 },
            new DemoCase{ title="H / Min + Max Width", description="Horizontal min and max boundaries.\n\nSmall hits min, Large hits max.", horizontalFit=ContentSizeFitter.FitMode.PreferredSize, verticalFit=ContentSizeFitter.FitMode.Unconstrained, minWidth=140, maxWidth=200, defaultContent=0 },
            new DemoCase{ title="V / Min Height", description="Vertical min boundary only.\n\nSwitch Small → Large: CSF shrinks below min; CCSF stops at minHeight.", horizontalFit=ContentSizeFitter.FitMode.Unconstrained, verticalFit=ContentSizeFitter.FitMode.PreferredSize, minHeight=100, defaultContent=0 },
            new DemoCase{ title="V / Max Height", description="Vertical max boundary only.\n\nSwitch Small → Large: CSF keeps growing; CCSF stops at maxHeight.", horizontalFit=ContentSizeFitter.FitMode.Unconstrained, verticalFit=ContentSizeFitter.FitMode.PreferredSize, maxHeight=150, defaultContent=2 },
            new DemoCase{ title="V / Min + Max Height", description="Vertical min and max boundaries.\n\nSmall hits min, Large hits max.", horizontalFit=ContentSizeFitter.FitMode.Unconstrained, verticalFit=ContentSizeFitter.FitMode.PreferredSize, minHeight=70, maxHeight=170, defaultContent=0 },
            new DemoCase{ title="Playground", description="Adjust fit modes, clamp limits, and content freely.\n\nExplore any combination.", horizontalFit=ContentSizeFitter.FitMode.PreferredSize, verticalFit=ContentSizeFitter.FitMode.PreferredSize, minWidth=120, maxWidth=320, minHeight=60, maxHeight=160, defaultContent=1 },
        };

        private int _currentCase;
        private int _contentIndex;
        private ContentSizeFitter.FitMode _hFit;
        private ContentSizeFitter.FitMode _vFit;
        private float _minW = -1, _maxW = -1, _minH = -1, _maxH = -1;

        private void Awake()
        {
            WireButtons();
        }

        private void Start()
        {
            SelectCase(0);
        }

        private void WireButtons()
        {
            WireArray(navButtons, SelectCase);
            WireArray(contentButtons, SetContent);
            WireArray(hFitButtons, i => { _hFit = (ContentSizeFitter.FitMode)i; ApplyState(); RefreshControls(); });
            WireArray(vFitButtons, i => { _vFit = (ContentSizeFitter.FitMode)i; ApplyState(); RefreshControls(); });

            Wire(minWOff, () => { _minW = -1; ApplyState(); RefreshControls(); });
            Wire(minWMinus, () => { _minW = Step(_minW, -20f); ApplyState(); RefreshControls(); });
            Wire(minWPlus, () => { _minW = Step(_minW, 20f); ApplyState(); RefreshControls(); });
            Wire(maxWOff, () => { _maxW = -1; ApplyState(); RefreshControls(); });
            Wire(maxWMinus, () => { _maxW = Step(_maxW, -20f); ApplyState(); RefreshControls(); });
            Wire(maxWPlus, () => { _maxW = Step(_maxW, 20f); ApplyState(); RefreshControls(); });
            Wire(minHOff, () => { _minH = -1; ApplyState(); RefreshControls(); });
            Wire(minHMinus, () => { _minH = Step(_minH, -10f); ApplyState(); RefreshControls(); });
            Wire(minHPlus, () => { _minH = Step(_minH, 10f); ApplyState(); RefreshControls(); });
            Wire(maxHOff, () => { _maxH = -1; ApplyState(); RefreshControls(); });
            Wire(maxHMinus, () => { _maxH = Step(_maxH, -10f); ApplyState(); RefreshControls(); });
            Wire(maxHPlus, () => { _maxH = Step(_maxH, 10f); ApplyState(); RefreshControls(); });
        }

        private static float Step(float value, float delta)
        {
            if (value < 0) return Mathf.Max(0, delta);
            return Mathf.Max(0, value + delta);
        }

        private static void Wire(Button b, Action action) { if (b != null) b.onClick.AddListener(() => action()); }
        private static void WireArray(Button[] arr, Action<int> action)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++) { int idx = i; if (arr[i] != null) arr[i].onClick.AddListener(() => action(idx)); }
        }

        public void SelectCase(int index)
        {
            if (index < 0 || index >= _cases.Length) return;
            _currentCase = index;
            var c = _cases[index];
            _hFit = c.horizontalFit; _vFit = c.verticalFit;
            _minW = c.minWidth; _maxW = c.maxWidth; _minH = c.minHeight; _maxH = c.maxHeight;
            _contentIndex = Mathf.Clamp(c.defaultContent, 0, ContentValues.Length - 1);

            if (caseTitle != null) caseTitle.text = c.title;
            if (caseDescription != null) caseDescription.text = c.description;
            if (pageTitle != null) pageTitle.text = c.title;
            if (pageDescription != null) pageDescription.text = c.description.Split('\n')[0];

            ApplyState();
            RefreshControls();
        }

        public void SetContent(int index)
        {
            _contentIndex = Mathf.Clamp(index, 0, ContentValues.Length - 1);
            if (left.label != null) left.label.text = ContentValues[_contentIndex];
            if (right.label != null) right.label.text = ContentValues[_contentIndex];
            RefreshContentButtons();
        }

        private void ApplyState()
        {
            ApplyToArea(left, false);
            ApplyToArea(right, true);
            SetContent(_contentIndex);
            RefreshNavButtons();
            RefreshControls();
            UpdateStats();
        }

        private void ApplyToArea(ComparisonArea a, bool clamped)
        {
            if (a?.fitter == null) return;
            a.fitter.horizontalFit = _hFit;
            a.fitter.verticalFit = _vFit;
            var c = a.fitter as ClampedContentSizeFitter;
            if (c != null)
            {
                c.minWidth = _minW; c.maxWidth = _maxW; c.minHeight = _minH; c.maxHeight = _maxH;
            }
            if (a.contentPanel != null)
            {
                var sz = a.contentPanel.sizeDelta;
                if (_hFit == ContentSizeFitter.FitMode.Unconstrained) sz.x = 340;
                if (_vFit == ContentSizeFitter.FitMode.Unconstrained) sz.y = 140;
                a.contentPanel.sizeDelta = sz;
            }
        }

        private void LateUpdate()
        {
            UpdateComparison(left);
            UpdateComparison(right);
            UpdateStats();
        }

        private void UpdateComparison(ComparisonArea a)
        {
            if (a?.fitter == null || a.contentPanel == null) return;
            var rect = a.contentPanel.rect;
            var clamped = a.fitter as ClampedContentSizeFitter;
            float minW = clamped != null ? clamped.minWidth : -1;
            float maxW = clamped != null ? clamped.maxWidth : -1;
            float minH = clamped != null ? clamped.minHeight : -1;
            float maxH = clamped != null ? clamped.maxHeight : -1;

            string wState = AxisState(rect.width, a.fitter.horizontalFit, minW, maxW, clamped != null);
            string hState = AxisState(rect.height, a.fitter.verticalFit, minH, maxH, clamped != null);
            bool hit = wState.Contains("Hit") || hState.Contains("Hit");

            if (a.info != null)
            {
                a.info.color = hit ? hitInfoColor : normalInfoColor;
                a.info.text = $"Size: {rect.width:0} x {rect.height:0}\nH: {a.fitter.horizontalFit}  Min {Fmt(minW)}  Max {Fmt(maxW)}  {wState}\nV: {a.fitter.verticalFit}  Min {Fmt(minH)}  Max {Fmt(maxH)}  {hState}";
            }

            if (a.contentOutline != null) { a.contentOutline.effectColor = hit ? hitOutline : (a.isClamped ? new Color(0.165f, 0.494f, 0.231f, 0.9f) : new Color(0.408f, 0.439f, 0.463f, 0.8f)); a.contentOutline.effectDistance = new Vector2(2, -2); }

            var areaRect = a.rangeArea;
            float halfW = areaRect != null ? areaRect.rect.width / 2f : 300f;
            float halfH = areaRect != null ? areaRect.rect.height / 2f : 250f;

            if (a.labelLayoutElement != null)
            {
                if (a.fitter.horizontalFit != ContentSizeFitter.FitMode.Unconstrained && maxW >= 0 && a.label != null)
                {
                    float wrapW = Mathf.Max(40f, maxW - 40f);
                    float natural = a.label.GetPreferredValues(a.label.text, Mathf.Infinity, Mathf.Infinity).x;
                    a.labelLayoutElement.preferredWidth = natural > wrapW + 1f ? wrapW : -1f;
                }
                else
                {
                    a.labelLayoutElement.preferredWidth = -1f;
                }
            }

            UpdateRangeBox(a.minBox, minW, minH, areaRect, "MIN", new Color(0.275f, 0.655f, 0.345f, 0.18f), new Color(0.275f, 0.655f, 0.345f, 0.25f), boundLabelColor);
            UpdateRangeBox(a.maxBox, maxW, maxH, areaRect, "MAX", new Color(0.80f, 0.36f, 0.18f, 0.12f), new Color(0.80f, 0.36f, 0.18f, 0.25f), new Color(0.80f, 0.36f, 0.18f, 0.9f));

            if (a.overflowLabel != null && areaRect != null)
            {
                bool overflow = rect.width > areaRect.rect.width - 8f || rect.height > areaRect.rect.height - 8f;
                a.overflowLabel.gameObject.SetActive(overflow);
                if (overflow) a.overflowLabel.text = clamped == null ? "Overflows display area (no clamp)" : "Overflows display area";
            }
        }

        private void UpdateRangeBox(RangeBox b, float w, float h, RectTransform area, string prefix, Color fill, Color border, Color labelColor)
        {
            if (b?.root == null) return;
            bool active = w >= 0 || h >= 0;
            b.root.gameObject.SetActive(active);
            if (!active || area == null) return;
            float areaW = area.rect.width;
            float areaH = area.rect.height;
            float bw = w >= 0 ? Mathf.Clamp(w, 0, areaW - 4f) : areaW - 4f;
            float bh = h >= 0 ? Mathf.Clamp(h, 0, areaH - 4f) : areaH - 4f;
            b.root.anchorMin = b.root.anchorMax = new Vector2(0.5f, 0.5f);
            b.root.pivot = new Vector2(0.5f, 0.5f);
            b.root.anchoredPosition = Vector2.zero;
            b.root.sizeDelta = new Vector2(Mathf.Max(0, bw), Mathf.Max(0, bh));
            if (b.image != null) b.image.color = fill;
            var outline = b.root.GetComponent<Outline>();
            if (outline != null) outline.effectColor = border;
            if (b.label != null)
            {
                b.label.color = labelColor;
                string ws = w >= 0 ? $"W {Fmt(w)}" : "W auto";
                string hs = h >= 0 ? $"H {Fmt(h)}" : "H auto";
                b.label.text = $"{prefix}  {ws}  {hs}";
            }
        }

        private void RefreshNavButtons() => RefreshButtons(navButtons, _currentCase, navSelected, navNormal, navSelectedText, navNormalText);
        private void RefreshContentButtons() => RefreshButtons(contentButtons, _contentIndex, controlSelected, controlNormal, controlSelectedText, controlNormalText);
        private void RefreshControls()
        {
            RefreshButtons(hFitButtons, (int)_hFit, controlSelected, controlNormal, controlSelectedText, controlNormalText);
            RefreshButtons(vFitButtons, (int)_vFit, controlSelected, controlNormal, controlSelectedText, controlNormalText);
            SetLimit(minWOff, minWValue, _minW);
            SetLimit(maxWOff, maxWValue, _maxW);
            SetLimit(minHOff, minHValue, _minH);
            SetLimit(maxHOff, maxHValue, _maxH);
            UpdateStats();
        }

        private void SetLimit(Button offBtn, TMP_Text valueText, float value)
        {
            if (valueText != null) valueText.text = Fmt(value);
            SetButtonStyle(offBtn, value < 0, controlSelected, controlNormal, controlSelectedText, controlNormalText);
        }

        private void RefreshButtons(Button[] arr, int selected, Color sel, Color norm, Color selText, Color normText)
        {
            if (arr == null) return;
            for (int i = 0; i < arr.Length; i++) SetButtonStyle(arr[i], i == selected, sel, norm, selText, normText);
        }

        private static void SetButtonStyle(Button b, bool selected, Color sel, Color norm, Color selText, Color normText)
        {
            if (b == null) return;
            var img = b.GetComponent<Image>();
            if (img != null) img.color = selected ? sel : norm;
            var t = b.GetComponentInChildren<TMP_Text>();
            if (t != null) t.color = selected ? selText : normText;
        }

        private void UpdateStats()
        {
            if (statsText == null) return;
            var c = ContentValues[_contentIndex].Split('\n')[0];
            statsText.text = $"H Fit: {_hFit}\nV Fit: {_vFit}\nMinW: {Fmt(_minW)}  MaxW: {Fmt(_maxW)}\nMinH: {Fmt(_minH)}  MaxH: {Fmt(_maxH)}\nContent: {c}";
        }

        private static string AxisState(float size, ContentSizeFitter.FitMode fit, float min, float max, bool isClamped)
        {
            if (fit == ContentSizeFitter.FitMode.Unconstrained) return "[Unconstrained]";
            if (!isClamped) return "[No Clamp]";
            bool hasMin = min >= 0; bool hasMax = max >= 0;
            if (!hasMin && !hasMax) return "[No Clamp]";
            bool hitMin = hasMin && size <= min + 0.5f;
            bool hitMax = hasMax && size >= max - 0.5f;
            if (hitMin && hitMax) return "[Hit Min+Max]";
            if (hitMax) return "[Hit Max]";
            if (hitMin) return "[Hit Min]";
            return "[Within Range]";
        }

        private static string Fmt(float v) => v >= 0 ? v.ToString("0") : "off";
    }
}
