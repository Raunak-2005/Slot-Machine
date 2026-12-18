using UnityEngine;
using System;
using System.Collections.Generic;
namespace SlotGame
{
    public class Wallet
    {
        public event Action<int> BalanceChanged;
        public int Balance { get; private set;}
        public Wallet (int startingBalance)
        {
            Balance = startingBalance;
        }
        public bool CanAfford(int amount) => amount > 0 && Balance >= amount;
        public bool TryPlaceBet(int amount)
        {
            if(!CanAfford(amount))
            {
                return false;
            }
            SetBalance(Balance - amount);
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
        private void SetBalance(int value)
        {
            Balance = value;
            BalanceChanged?.Invoke(Balance);
        }
    }
}