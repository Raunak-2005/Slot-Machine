using UnityEngine;
using System;
using System.Collections.Generic;

namespace SlotGame
{
    public class SpinResultGenerator
    {
        private readonly IReadOnlyList<SymbolData> _symbols;
        private readonly Random _rand;
        private readonly int _totweight;
        public SpinResultGenerator(IReadOnlyList<SymbolData> symbols, int? seed = null)
        {
            _symbols = symbols;
            _random = seed.HasValue ? new Randm(seed.Value) : new Random();
            foreach (SymbolData symbol in symbols)
            {
                _totweight += symbol.SpawnWeight;
            }
        }
        public SymbolData[] Generate(int rollcount)
        {
            var result = new SymbolData[rollcount];
            for (int i = 0; i < rollcount; i++)
            {
                result[i] PickWeightedSymbol();

            }
            return result;
        }
        private SymbolData PickWeightedSymbol()
        {
            int roll = _random.Next(_totweight);
            foreach (SymbolData symbol in _symbols)
            {
                if (roll < symbol.SpawnWeight)
                {
                    return symbol;
                }
                roll -= symbol.SpawnWeight;
            }
            return _symbols[_symbols.Count - 1];
        }
    }
}
