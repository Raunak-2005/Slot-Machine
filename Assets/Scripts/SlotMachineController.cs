using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

namespace SlotGame
{
    public class SlotMachineController : MonoBehaviour
    {
        [SerializeField] private SymbolData[] _symbols;
        [SerializeField] private SlotController[] _slots;
        [SerializeField] private float _minspintime = 0.8f;
        [SerializeField] private float _delaybtwnstops = 0.35f;
        [SerializeField] private int _startbalance = 1000;
        [SerializeField] private int []_betsteps = {10,20,50,100};
        [SerializeField] private bool _useseed;
        [SerializeField] private int _seed = 12345;
        private SpinResultGenerator _resultGen;
        private WinEvaluator _wineval;
        public event Action SpinStarted;
        public event Action<SymbolData[], int> SpinCompleted;
        public event Action InsufficientBalance;
        public event Action BalanceRefilled;
        public Wallet Wallet {get;private set;}
        public IReadOnlyList<SymbolData> Symbols => _symbols;
        public bool isspinning {get; private set;}
        private void Awake()
        {
            _resultGen = new SpinResultGenerator(_symbols, _useseed?_seed:(int?)null);
            _wineval = new WinEvaluator();
            Wallet = new Wallet(_startbalance,_betsteps);
        }
        private void Start()
        {
            foreach (SlotController slot in _slots)
            {
                slot.Initialize(_symbols);
            }
        }
        [ContextMenu("Debug: Spin")]
        public void RequestSpin()
        {
            if (isspinning)
            {
                return;
            }
            int bet = Wallet.CurrentBet;
            if(!Wallet.TryPlaceBet())
            {
                HandleCantAffordBet();
                return;
            }
            StartCoroutine(SpinRoutine(bet));
        }
        public void IncreaseBet()
        {
            if(!isspinning) Wallet.IncreaseBet();
        }
        public void DecreaseBet()
        {
            if(!isspinning) Wallet.DecreaseBet();
        }
        private IEnumerator SpinRoutine(int bet)
        {
            isspinning = true;
            SpinStarted?.Invoke();
            SymbolData[] result = _resultGen.Generate(_slots.Length);
            int payout = _wineval.CalcPayout(result, bet);
            foreach (SlotController slot in _slots)
            {
                slot.StartSpin();
            }
            yield return new WaitForSeconds(_minspintime);
            for (int i = 0; i < _slots.Length; i++)
            {
                _slots[i].StopOn(result[i]);
                yield return new WaitForSeconds(_delaybtwnstops);
            }
            yield return new WaitUntil(AreAllSlotsStopped);
            Wallet.AddWinnings(payout);
            isspinning = false;
            SpinCompleted?.Invoke(result,payout);
        }
        private void HandleCantAffordBet()
        {
            if(Wallet.Balance < Wallet.MinBet)
            {
                Wallet.Refill(_startbalance);
                BalanceRefilled?.Invoke();
            }
            else
            {
                InsufficientBalance?.Invoke();
            }
        }
        private bool AreAllSlotsStopped()
        {
            foreach (SlotController slot in _slots)
            {
                if(slot.isspinning)
                    return false;
            }
            return true;
        }
    }
}
