using System.Collections.Generic;
using TMPro;
using UnityEngine.UI;
using UnityEngine;

namespace SlotGame
{
    public class SlotUI : MonoBehaviour
    {
        private static readonly int PullTriggerId = Animator.StringToHash("Pull");
        private static readonly int WinTriggerId = Animator.StringToHash("Win");
        [SerializeField] private SlotMachineController _slotMachine;
        [SerializeField] private TMP_Text _balanceText;
        [SerializeField] private TMP_Text _messageText;
        [SerializeField] private Button[] _betbuttons;
        [SerializeField] private Button _quitbutton;
        [SerializeField] private Animator _leverAnimator;
        [SerializeField] private Animator _messageAnimator;
        private Wallet _wallet;
        private IReadOnlyList<int> _betsteps;
        private void Start()
        {
            _wallet = _slotMachine.Wallet;
            _betsteps = _slotMachine.BetSteps;
            SetUpBetButtons();
            SetUpQuitButton();
            _wallet.BalanceChanged += HandleBalanceChanged;
            _slotMachine.SpinStarted += HandleSpinStarted;
            _slotMachine.SpinCompleted += HandleSpinCompleted;
            _slotMachine.BalanceRefilled += HandleBalanceRefilled;
            HandleBalanceChanged(_wallet.Balance);
            ShowMessage("Choose a bet to spin");
        }
        private void OnDestroy()
        {
            if(_wallet != null)
                _wallet.BalanceChanged -= HandleBalanceChanged;
            if(_slotMachine != null)
            {
                _slotMachine.SpinStarted -= HandleSpinStarted;
                _slotMachine.SpinCompleted -= HandleSpinCompleted;
                _slotMachine.BalanceRefilled -= HandleBalanceRefilled;
            }
        }
        private void SetUpBetButtons()
        {
            int count = Mathf.Min(_betbuttons.Length, _betsteps.Count);
            for (int i = 0; i < count; i++)
            {
                int betamt = _betsteps[i];
                Button button = _betbuttons[i];
                TMP_Text label = button.GetComponentInChildren<TMP_Text>();
                if (label != null)
                {
                    label.text = betamt.ToString();
                }
                button.onClick.AddListener(()=>_slotMachine.RequestSpin(betamt));
            }
        }
        private void SetUpQuitButton()
        {
            #if UNITY_WEBGL && !UNITY_EDITOR
                _quitbutton.gameObject.SetActive(false);
            #else
                _quitbutton.onClick.AddListener(QuitGame);
            #endif
        }
        private void HandleSpinStarted()
        {
            RefreshBetButtons();
            ShowMessage("Good Luck!");
            if(_leverAnimator !=null)
            {
                _leverAnimator.SetTrigger(PullTriggerId);
            }
        }
        private void HandleSpinCompleted(SymbolData[] result,int payout)
        {
            RefreshBetButtons();
            if(payout>0)
            {
                ShowMessage($"3x {result[0].DisplayName}! You win {payout}!");
                if (_messageAnimator != null)
                {
                    _messageAnimator.SetTrigger(WinTriggerId);
                }
            }
            else
            {
                ShowMessage("You Lost, Try Again!!");
            }
        }
        private void HandleBalanceRefilled() => ShowMessage("Out of Money!! Balance Refilled");
        private void HandleBalanceChanged(int balance)
        {
            _balanceText.text = $"Balance: {balance}";
            RefreshBetButtons();
        }
        private void RefreshBetButtons()
        {
            int count = Mathf.Min(_betbuttons.Length, _betsteps.Count);
            for(int i = 0; i < count; i++)
            {
                _betbuttons[i].interactable = !_slotMachine.isspinning && _wallet.CanAfford(_betsteps[i]);
            }
        }
        private void ShowMessage(string message) => _messageText.text = message;
        private static void QuitGame()
        {
            #if UNITY_EDITOR
                UnityEditor.EditorApplication.isPlaying = false;
            #else
                Application.Quit();
            #endif
        }
    }

}