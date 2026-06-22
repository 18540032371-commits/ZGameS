using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace BlockStars
{
    /// <summary>
    /// Reusable info UI: a modal dialog (title/message + OK/optional Cancel) and a transient toast.
    /// Lives on the top-most layer so it appears above every screen. Built procedurally.
    /// </summary>
    public class PopupManager : MonoBehaviour
    {
        private ColorPaletteSO _palette;
        private RectTransform _root;
        private CanvasGroup _rootGroup;

        // dialog
        private CanvasGroup _dialogGroup;
        private RectTransform _dialogPanel;
        private TextMeshProUGUI _title, _message;
        private Button _okBtn, _cancelBtn;
        private TextMeshProUGUI _okLabel, _cancelLabel;
        private Action _onOk, _onCancel;

        // toast
        private CanvasGroup _toastGroup;
        private RectTransform _toastRect;
        private TextMeshProUGUI _toastText;
        private Coroutine _toastCo;

        public void Build(Transform parent, ColorPaletteSO palette)
        {
            _palette = palette;
            _root = UIFactory.ScreenRoot("PopupLayer", parent).GetComponent<RectTransform>();
            _rootGroup = _root.GetComponent<CanvasGroup>();
            _rootGroup.blocksRaycasts = false;
            BuildDialog();
            BuildToast();
        }

        // ---------------- Dialog ----------------

        private void BuildDialog()
        {
            _dialogGroup = UIFactory.ScreenRoot("Dialog", _root);
            var dimRect = (RectTransform)_dialogGroup.transform;
            UIFactory.Overlay("Dim", dimRect, 0.7f);

            _dialogPanel = (RectTransform)UIFactory.Panel("Panel", dimRect, new Vector2(720, 440), Vector2.zero,
                _palette.PanelBg, 25, true, _palette.PanelBorder, UIFactory.ModalPanelAlpha).transform;

            _title = UIFactory.Text("Title", _dialogPanel, StringKeys.Notice, 40f, _palette.White,
                new Vector2(0, 150), new Vector2(640, 60), bold: true);
            _message = UIFactory.Text("Message", _dialogPanel, "", 28f, new Color(1, 1, 1, 0.85f),
                new Vector2(0, 20), new Vector2(620, 180));

            (_okBtn, _okLabel) = MakeButton("OK", new Vector2(0, -150), _palette.ButtonPrimary, () =>
            {
                var cb = _onOk; HideDialog(); cb?.Invoke();
            });
            (_cancelBtn, _cancelLabel) = MakeButton("Cancel", new Vector2(-180, -150), _palette.ButtonSecondary, () =>
            {
                var cb = _onCancel; HideDialog(); cb?.Invoke();
            });

            _dialogGroup.alpha = 0f;
            _dialogGroup.interactable = false;
            _dialogGroup.blocksRaycasts = false;
        }

        private (Button, TextMeshProUGUI) MakeButton(string name, Vector2 pos, Color bg, Action onClick)
        {
            var size = UIFactory.Btn1Size(new Vector2(300f, 84f));
            var rt = UIFactory.Rect(name, _dialogPanel, size, pos);
            var img = rt.gameObject.AddComponent<Image>();
            var sprite = UIFactory.BtnLevel2;
            if (sprite != null)
            {
                img.sprite = sprite;
                img.type = Image.Type.Simple;
                img.color = Color.white;
            }
            else
            {
                img.sprite = SpriteFactory.RoundedRect(20);
                img.type = Image.Type.Sliced;
                img.color = bg;
            }
            var btn = rt.gameObject.AddComponent<Button>();
            btn.targetGraphic = img;
            var label = UIFactory.Text("Label", rt, "", 28f, _palette.White, Vector2.zero, size, bold: true);
            btn.onClick.AddListener(() =>
            {
                Services.Audio?.PlaySfx("button");
                Services.UI?.PressButton(rt);
                onClick();
            });
            return (btn, label);
        }

        /// <summary>Single-button info dialog.</summary>
        public void ShowMessage(string message, string title = null, Action onOk = null)
        {
            Show(title ?? StringKeys.Notice, message, StringKeys.Ok, onOk, null, null);
        }

        /// <summary>Confirm dialog with OK + Cancel.</summary>
        public void ShowConfirm(string title, string message, Action onOk, Action onCancel = null,
            string okLabel = null, string cancelLabel = null)
        {
            Show(title, message, okLabel ?? StringKeys.Ok, onOk, cancelLabel ?? StringKeys.Cancel, onCancel);
        }

        private void Show(string title, string message, string okText, Action onOk, string cancelText, Action onCancel)
        {
            _title.text = title;
            _message.text = message;
            _onOk = onOk;
            _onCancel = onCancel;

            _okLabel.text = okText;
            bool hasCancel = cancelText != null;
            _cancelBtn.gameObject.SetActive(hasCancel);
            _cancelLabel.text = cancelText ?? "";
            ((RectTransform)_okBtn.transform).anchoredPosition = hasCancel ? new Vector2(180, -150) : new Vector2(0, -150);

            _root.SetAsLastSibling();
            _rootGroup.blocksRaycasts = true;
            _dialogGroup.gameObject.SetActive(true);
            _dialogPanel.SetAsLastSibling();
            _dialogGroup.alpha = 1f;
            _dialogGroup.interactable = true;
            _dialogGroup.blocksRaycasts = true;
            StartCoroutine(Ease.Scale(_dialogPanel, Vector3.one * 0.6f, Vector3.one, 0.35f, Ease.OutBack));
        }

        public void HideDialog()
        {
            _onOk = null; _onCancel = null;
            _dialogGroup.alpha = 0f;
            _dialogGroup.interactable = false;
            _dialogGroup.blocksRaycasts = false;
            _rootGroup.blocksRaycasts = false;
        }

        // ---------------- Toast ----------------

        private void BuildToast()
        {
            var go = new GameObject("Toast", typeof(RectTransform), typeof(CanvasGroup));
            _toastRect = (RectTransform)go.transform;
            _toastRect.SetParent(_root, false);
            _toastRect.anchorMin = _toastRect.anchorMax = new Vector2(0.5f, 0.5f);
            _toastRect.sizeDelta = new Vector2(760, 110);
            _toastRect.anchoredPosition = new Vector2(0, 560);
            _toastGroup = go.GetComponent<CanvasGroup>();
            _toastGroup.blocksRaycasts = false;

            var bg = go.AddComponent<Image>();
            bg.sprite = SpriteFactory.RoundedRect(24, 2, true);
            bg.type = Image.Type.Sliced;
            bg.color = _palette.PanelBg;
            bg.raycastTarget = false;

            _toastText = UIFactory.Text("Text", _toastRect, "", 26f, _palette.White, Vector2.zero, new Vector2(700, 100));
            _toastGroup.alpha = 0f;
        }

        public void ShowToast(string message, float duration = 2f)
        {
            _toastText.text = message;
            Services.Audio?.PlayToast();
            _root.SetAsLastSibling();
            if (_toastCo != null) StopCoroutine(_toastCo);
            _toastCo = StartCoroutine(ToastRoutine(duration));
        }

        private IEnumerator ToastRoutine(float duration)
        {
            Vector2 from = new Vector2(0, 500);
            Vector2 to = new Vector2(0, 560);
            _toastRect.anchoredPosition = from;
            float t = 0f;
            while (t < 0.25f)
            {
                t += Time.unscaledDeltaTime;
                float k = t / 0.25f;
                _toastGroup.alpha = k;
                _toastRect.anchoredPosition = Vector2.Lerp(from, to, Ease.OutCubic(k));
                yield return null;
            }
            _toastGroup.alpha = 1f;
            yield return new WaitForSecondsRealtime(duration);
            t = 0f;
            while (t < 0.3f)
            {
                t += Time.unscaledDeltaTime;
                _toastGroup.alpha = 1f - t / 0.3f;
                yield return null;
            }
            _toastGroup.alpha = 0f;
            _toastCo = null;
        }
    }
}
