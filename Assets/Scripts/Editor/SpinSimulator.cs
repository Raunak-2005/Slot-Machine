using UnityEngine;
using UnityEditor;
using System.Linq;

namespace SlotGame.EditorTools
{
    public static class SpinSimulator
    {
        private const int SpinCount = 100_000;
        private const int cols = 3;
        private const int bet = 1;
        private const int seed = 1020;
        [MenuItem("Slot/Simulate 100,000 Spins")]
        private static void RunSimulation()
        {
            SymbolData[] symbols = AssetDatabase.FindAssets("t:SymbolData").Select(guid => AssetDatabase.LoadAssetAtPath<SymbolData>(AssetDatabase.GUIDToAssetPath(guid))).ToArray();
            if (symbols.Length == 0)
            {
                return;
            }
            var generator = new SpinResultGenerator(symbols,seed);
            var evaluator = new WinEvaluator();
            int winningSpins = 0;
            long totalPaid = 0;
            for (int i = 0; i < SpinCount; i++)
            {
                SymbolData[] result = generator.Generate(cols);
                int payout = evaluator.CalcPayout(result,bet);
                if(payout > 0)
                {
                    winningSpins++;
                    totalPaid += payout;
                }
            }
            float hitrate = (float)winningSpins/SpinCount;
            float rtp = (float)totalPaid/((long)SpinCount*bet);
            Debug.Log($"[SpinSimulator] {SpinCount:N0} spins | Hit rate: {hitrate:P2} | RTP: {rtp:P2}");
        }
    }
}

