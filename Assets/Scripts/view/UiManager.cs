using core;
using DG.Tweening;
using models;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace view
{
    public class UiManager : MonoBehaviour
    {
        [Header("General Texts")]
        [SerializeField] private TMP_Text potText;
        [SerializeField] private TMP_Text playerChipsText;
        [SerializeField] private TMP_Text aiChipsText;
        [SerializeField] private TMP_Text timerText;
        [SerializeField] private TMP_Text stateText;
        [SerializeField] private TMP_Text winnerText;

        [Header("Button & Button Texts References")]
        [SerializeField] private Button callButton;
        [SerializeField] private Button raiseButton;
        [SerializeField] private TMP_Text callButtonText;
        [SerializeField] private TMP_Text raiseButtonText;

        [Header("Buttons Panel Object")]
        [SerializeField] private GameObject buttonsPanel;

        [Header("Instance of the Game Controller")]
        [SerializeField] private GameController game;

        private Tween stateMoveTween;
        private Tween stateFadeTween;
        private Tween winnerScaleTween;
        private Tween winnerFadeTween;
        private Tween potScaleTween;

        private void Start()
        {
            stateText.gameObject.SetActive(false);
            winnerText.gameObject.SetActive(false);
        }

        private void OnEnable()
        {
            game.OnUIUpdate += UpdateUI;
            game.OnStateMessage += AnimateStateText;
            game.OnWinnerMessage += ShowWinnerText;
            game.OnBetButtonsUpdate += UpdateBetButtons;
            game.OnTurnChanged += SetPlayerTurn;
        }

        private void OnDisable()
        {
            game.OnUIUpdate -= UpdateUI;
            game.OnStateMessage -= AnimateStateText;
            game.OnWinnerMessage -= ShowWinnerText;
            game.OnBetButtonsUpdate -= UpdateBetButtons;
            game.OnTurnChanged -= SetPlayerTurn;

            KillAllTweens();
        }

        private void OnDestroy()
        {
            KillAllTweens();
        }

        private void KillAllTweens()
        {
            stateMoveTween?.Kill();
            stateFadeTween?.Kill();
            winnerScaleTween?.Kill();
            winnerFadeTween?.Kill();
            potScaleTween?.Kill();

            stateMoveTween = null;
            stateFadeTween = null;
            winnerScaleTween = null;
            winnerFadeTween = null;
            potScaleTween = null;

            if (stateText != null)
            {
                stateText.DOKill();
                stateText.rectTransform.DOKill();
            }

            if (winnerText != null)
            {
                winnerText.DOKill();
                winnerText.transform.DOKill();
            }

            if (potText != null)
            {
                potText.transform.DOKill();
            }
        }

        public void SetPlayerTurn(bool isPlayerTurn)
        {
            buttonsPanel.SetActive(isPlayerTurn);
        }

        public void OnFold()
        {
            game.PlayerFold();
        }

        public void OnCall()
        {
            game.PlayerCall();
        }

        public void OnRaise()
        {
            game.PlayerRaise();
        }

        public void OnRestart()
        {
            game.RestartGame();
        }

        public void UpdateUI(PlayerModel player, PlayerModel ai, int pot)
        {
            potText.text = $"Pot: {pot}";
            playerChipsText.text = $"Player Chips: {player.Chips}";
            aiChipsText.text = $"AI Chips: {ai.Chips}";
        }

        public void UpdateTimer(int seconds)
        {
            timerText.text = $"Timer: {seconds}";
        }

        public void AnimateStateText(string msg, float duration)
        {
            if (stateText == null)
            {
                return;
            }

            stateMoveTween?.Kill();
            stateFadeTween?.Kill();
            stateText.DOKill();
            stateText.rectTransform.DOKill();

            stateText.gameObject.SetActive(true);
            stateText.DOFade(1f, 0f);
            stateText.text = msg;

            RectTransform rectTransform = stateText.rectTransform;
            Vector2 startPos = rectTransform.anchoredPosition;

            stateMoveTween = rectTransform.DOAnchorPos(rectTransform.anchoredPosition + new Vector2(0, 50), duration)
                .SetEase(Ease.OutQuad);

            stateFadeTween = stateText.DOFade(0f, duration)
                .OnComplete(() =>
                {
                    if (stateText == null)
                    {
                        return;
                    }

                    stateText.gameObject.SetActive(false);
                    stateText.rectTransform.anchoredPosition = startPos;
                });
        }

        public void ShowWinnerText(string msg, float duration)
        {
            if (winnerText == null)
            {
                return;
            }

            winnerScaleTween?.Kill();
            winnerFadeTween?.Kill();
            winnerText.DOKill();
            winnerText.transform.DOKill();

            winnerText.text = msg;
            winnerText.DOFade(1f, 0f);
            winnerText.gameObject.SetActive(true);

            AnimatePotText();

            winnerScaleTween = winnerText.transform
                .DOScale(1.3f, duration)
                .SetLoops(4, LoopType.Yoyo);

            winnerFadeTween = winnerText.DOFade(0f, duration)
                .SetDelay(duration / 2f)
                .OnComplete(() =>
                {
                    if (winnerText != null)
                    {
                        winnerText.gameObject.SetActive(false);
                    }
                });
        }

        public void AnimatePotText()
        {
            if (potText == null)
            {
                return;
            }

            potScaleTween?.Kill();
            potText.transform.DOKill();

            potScaleTween = potText.transform
                .DOScale(1.3f, 0.5f)
                .SetLoops(2, LoopType.Yoyo);
        }

        public void UpdateBetButtons(int currentBet, int raiseAmount, int playerChips)
        {
            callButtonText.text = $"Call ({currentBet})";
            raiseButtonText.text = $"Raise ({currentBet + raiseAmount})";

            callButton.interactable = playerChips >= currentBet;
            raiseButton.interactable = playerChips >= (currentBet + raiseAmount);
        }
    }
}
