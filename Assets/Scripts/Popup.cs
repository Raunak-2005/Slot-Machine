using UnityEngine;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine.UI;

namespace SlotGame
{
    public class Popup : MonoBehaviour
    {
        [SerializeField] private SlotMachineController _slotMachine;
        [SerializeField] private GameObject _popupRoot;
        [SerializeField] private TMP_Text _paytableText;
        [SerializeField] private Button _openButton;
        [SerializeField] private Button _closeButton;
        private void Start()
        {
            _paytableText.text = BuildPaytableText();
            _openButton.onClick.AddListener(Open);
            _closeButton.onClick.AddListener(Close);
            Close();
        }
        private void OnDestroy()
        {
            _openButton.onClick.RemoveListener(Open);
            _closeButton.onClick.RemoveListener(Close);
        }
        public void Open() => _popupRoot.SetActive(true);
        public void Close() => _popupRoot.SetActive(false);
        private string BuildPaytableText()
        {
            var builder = new StringBuilder();
            builder.AppendLine("PAYTABLE");
            builder.AppendLine();
            foreach(SymbolData symbol in _slotMachine.Symbols.OrderByDescending(s => s.PayMult))
            {
                builder.AppendLine($"3x {symbol.DisplayName} = {symbol.PayMult}x bet");
            }
            builder.AppendLine();
            builder.AppendLine("Match all 3 items to win");
            return builder.ToString();
        }
    }
}
