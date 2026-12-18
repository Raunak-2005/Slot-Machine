using UnityEngine;

namespace SlotGame
{
    [CreateAssetMenu(fileName = "SymbolData", menuName = "Slot/Symbol Data")]
    public class SymbolData: ScriptableObject
    {
        [SerializeField] private string _displayName;
        [SerializeField] private Sprite _sprite;
        [SerializeField, Min(0)] private int _payoutMult = 1;
        [SerializeField, Min(1)] private int _spawnWeight = 1;
        public string DisplayName => _displayName;
        public Sprite Sprite => _sprite;
        public int PayMult => _payoutMult;
        public int SpawnWeight => _spawnWeight;
    }
}
