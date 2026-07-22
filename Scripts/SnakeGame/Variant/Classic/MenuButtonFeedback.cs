using System;
using Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SnakeGame.Variant.Classic
{
    /// <summary>
    /// Audio and visual feedback for menu buttons:
    /// ">" prefix on hover and SFX on hover and click.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MenuButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
    {
        [Header("Visual")]
        [SerializeField]
        private TextMeshProUGUI label;

        [SerializeField]
        private string hoverPrefix = ">";

        [Header("Audio")]
        [SerializeField]
        private AudioClip hoverSfx;

        [SerializeField]
        private AudioClip clickSfx;

        private string _baseText;
        private Button _button;

        private void Awake()
        {
            if (label != null) _baseText = label.text;
            _button = GetComponent<Button>();
        }

        private void Start()
        {
            GetComponent<Button>().onClick.AddListener(HandleClick);
        }

        private void OnDestroy()
        {
            if (_button != null) _button.onClick.RemoveListener(HandleClick);
        }

        public void OnPointerEnter(PointerEventData eventData)
        {
            if (label != null) label.text = hoverPrefix + _baseText;
            if (hoverSfx != null) AudioManager.Instance.PlaySfx(hoverSfx);
        }

        public void OnPointerExit(PointerEventData eventData)
        {
            if (label != null) label.text = _baseText;
        }

        private void HandleClick()
        {
            if (clickSfx != null) AudioManager.Instance.PlaySfx(clickSfx);
        }
    }
}