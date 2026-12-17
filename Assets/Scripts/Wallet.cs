using UnityEngine;
using System;
using System.Collections.Generic;
namespace SlotGame
{
    public class Wallet
    {
        public event Action<int> BalanceChanged;
        public event Action<int> BetChanged;
        private readonly int[] _betsteps;
        private int _betindex;
        public int Balance { get; private set;}
        public int CurrentBet => _betSteps[_betIndex];
        public int MinBet => _betSteps[0];
        public bool BetAfford => Balance >= CurrentBet;
        public Wallet (int startingBalance, int[] betSteps)
        {
            Balance = startingBalance;
            _betSteps = betSteps;
        }
        public bool TryPlaceBet()
        {
            if(!BetAfford)
            {
                return false;
            }
            SetBalance(Balance - CurrentBet);
            return true;
        }
        public void AddWinnings(int amount)
        {
            if( amount > 0)
            {
                SetBalance(Balance+amount);
            }
        }
        public void Refill(int amount) => SetBalance(amount);
        public void IncreaseBet() => SetBetIndex(_betIndex+1);
        public void DecreaseBet() => SetBetIndex(_betIndex-1);
        private void SetBetIndex(int index)
        {
            int clampind = Math.Clamp(index, 0, _betSteps.Length - 1);
            if(clampedIndex == _betIndex)
            {
                return;
            }
            _betIndex = clampedIndex;
            BetChanged?.Invoke(CurrentBet);
        }
        private void SetBalance(int value)
        {
            Balance = value;
            BalaneChanged?.Invoke(Balance);
        }
    }
}