using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.ClampedContentSizeFitter
{
    /// <summary>
    /// A <see cref="ContentSizeFitter"/> that additionally clamps the fitted size on each axis
    /// to an optional minimum and maximum. A limit of <see cref="DisabledSentinel"/> disables that limit.
    /// </summary>
    [AddComponentMenu("Layout/Clamped Content Size Fitter", 142)]
    [ExecuteAlways]
    [RequireComponent(typeof(RectTransform))]
    public class ClampedContentSizeFitter : ContentSizeFitter
    {
        /// <summary>Sentinel value meaning a min/max limit is disabled. Any negative value disables it at runtime.</summary>
        public const float DisabledSentinel = -1f;

        [System.NonSerialized] private RectTransform _rectTransform;

        [SerializeField, Tooltip("Minimum width in local units. DisabledSentinel (-1) or any negative value disables it. Does nothing when horizontal fit is Unconstrained. NaN/Infinity are normalized to disabled.")]
        private float _minWidth = DisabledSentinel;

        [SerializeField, Tooltip("Maximum width in local units. DisabledSentinel (-1) or any negative value disables it. Does nothing when horizontal fit is Unconstrained. NaN/Infinity are normalized to disabled.")]
        private float _maxWidth = DisabledSentinel;

        [SerializeField, Tooltip("Minimum height in local units. DisabledSentinel (-1) or any negative value disables it. Does nothing when vertical fit is Unconstrained. NaN/Infinity are normalized to disabled.")]
        private float _minHeight = DisabledSentinel;

        [SerializeField, Tooltip("Maximum height in local units. DisabledSentinel (-1) or any negative value disables it. Does nothing when vertical fit is Unconstrained. NaN/Infinity are normalized to disabled.")]
        private float _maxHeight = DisabledSentinel;

        /// <summary>
        /// Minimum width in local units applied when horizontal fitting is not <see cref="FitMode.Unconstrained"/>.
        /// <see cref="DisabledSentinel"/> (or any negative value) disables the minimum. NaN/Infinity are normalized to disabled.
        /// </summary>
        public float MinWidth
        {
            get => NormalizeLimit(_minWidth);
            set
            {
                _minWidth = NormalizeLimit(value);
                NormalizeRange();
                SetDirty();
            }
        }

        /// <summary>
        /// Maximum width in local units applied when horizontal fitting is not <see cref="FitMode.Unconstrained"/>.
        /// <see cref="DisabledSentinel"/> (or any negative value) disables the maximum. NaN/Infinity are normalized to disabled.
        /// </summary>
        public float MaxWidth
        {
            get => NormalizeLimit(_maxWidth);
            set
            {
                _maxWidth = NormalizeLimit(value);
                NormalizeRange();
                SetDirty();
            }
        }

        /// <summary>
        /// Minimum height in local units applied when vertical fitting is not <see cref="FitMode.Unconstrained"/>.
        /// <see cref="DisabledSentinel"/> (or any negative value) disables the minimum. NaN/Infinity are normalized to disabled.
        /// </summary>
        public float MinHeight
        {
            get => NormalizeLimit(_minHeight);
            set
            {
                _minHeight = NormalizeLimit(value);
                NormalizeRange();
                SetDirty();
            }
        }

        /// <summary>
        /// Maximum height in local units applied when vertical fitting is not <see cref="FitMode.Unconstrained"/>.
        /// <see cref="DisabledSentinel"/> (or any negative value) disables the maximum. NaN/Infinity are normalized to disabled.
        /// </summary>
        public float MaxHeight
        {
            get => NormalizeLimit(_maxHeight);
            set
            {
                _maxHeight = NormalizeLimit(value);
                NormalizeRange();
                SetDirty();
            }
        }

        /// <summary>
        /// Runs base horizontal fitting, then clamps width to min/max when horizontal fitting is not
        /// <see cref="FitMode.Unconstrained"/>.
        /// </summary>
        public override void SetLayoutHorizontal()
        {
            base.SetLayoutHorizontal();
            ClampAxis(RectTransform.Axis.Horizontal);
        }

        /// <summary>
        /// Runs base vertical fitting, then clamps height to min/max when vertical fitting is not
        /// <see cref="FitMode.Unconstrained"/>.
        /// </summary>
        public override void SetLayoutVertical()
        {
            base.SetLayoutVertical();
            ClampAxis(RectTransform.Axis.Vertical);
        }

        private void ClampAxis(RectTransform.Axis axis)
        {
            bool isHorizontal = axis == RectTransform.Axis.Horizontal;
            FitMode fitMode = isHorizontal ? horizontalFit : verticalFit;
            if (fitMode == FitMode.Unconstrained)
                return;

            float minLimit = NormalizeLimit(isHorizontal ? _minWidth : _minHeight);
            float maxLimit = NormalizeLimit(isHorizontal ? _maxWidth : _maxHeight);
            NormalizePair(ref minLimit, ref maxLimit);

            if (_rectTransform == null)
                _rectTransform = GetComponent<RectTransform>();

            // Clamp the actual rendered size, not sizeDelta. On stretched anchors,
            // rect.size == sizeDelta + parentSize * (anchorMax - anchorMin).
            float currentSize = isHorizontal ? _rectTransform.rect.width : _rectTransform.rect.height;
            float clampedSize = currentSize;
            if (minLimit >= 0f) clampedSize = Mathf.Max(clampedSize, minLimit);
            if (maxLimit >= 0f) clampedSize = Mathf.Min(clampedSize, maxLimit);
            _rectTransform.SetSizeWithCurrentAnchors(axis, clampedSize);
        }

        private static float NormalizeLimit(float value)
        {
            // Disabled for NaN/Infinity; any negative value disables the limit.
            if (float.IsNaN(value) || float.IsInfinity(value) || value < 0f)
                return DisabledSentinel;
            return value;
        }

        private void NormalizeRange()
        {
            NormalizePair(ref _minWidth, ref _maxWidth);
            NormalizePair(ref _minHeight, ref _maxHeight);
        }

        private static void NormalizePair(ref float min, ref float max)
        {
            min = NormalizeLimit(min);
            max = NormalizeLimit(max);
            if (min >= 0f && max >= 0f && min > max)
                max = min;
        }

#if UNITY_EDITOR
        protected override void OnValidate()
        {
            NormalizeRange();
            base.OnValidate();
        }
#endif
    }
}
