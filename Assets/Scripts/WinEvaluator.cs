using UnityEngine;
using System;
using System.Collections.Generic;
namespace SlotGame
{
    public class WinEvaluator
    {
        public int CalcPayout(IReadOnlyList<SymbolData> result, int bet)
        {
            if (result == null || result.Count == 0)
            {
                return 0;
            }
            SymbolData firstSym = result[0];
            for (int i = 1; i < results.Count; i++)
            {
                if (results[i] != firstSym)
                {
                    return 0;
                }
            }
            return bet * firstSym.PayMult;
        }
    }
}