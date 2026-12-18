using UnityEngine;
using System.Collections.Generic;
using UnityEngine.UI;

namespace SlotGame
{
        public class SlotController : MonoBehaviour
    {
        private enum SlotState {Idle, Spinning, Stopping}
        [SerializeField] private Image _symPrefab;
        [SerializeField, Min(3)] private int _symcount = 4;
        [SerializeField] private float _maxspeed = 3000f;
        [SerializeField] private float _acclntime = 0.2f;
        [SerializeField, Range(0f,3f)] private float _overshoot = 0.8f;
        private readonly List<Image> _symbImg = new List<Image>();
        private IReadOnlyList<SymbolData> _sympool;
        private float _cellH;
        private SlotState _state = SlotState.Idle;
        private float _curspeed;
        private float _spinelapsed;

        private SymbolData _pendingtarget;
        private RectTransform _targetsym;
        private float _stopdist;
        private float _stopdur;
        private float _stopelap;
        private float _lastprogress;
        public bool isspinning => _state != SlotState.Idle;

        public void Initialize(IReadOnlyList<SymbolData> symbolpool)
        {
            _sympool = symbolpool;
            _cellH = ((RectTransform)transform).rect.height;
            for (int i = 0; i<_symcount;i++)
            {
                Image img = Instantiate(_symPrefab, transform);
                img.rectTransform.anchoredPosition = new Vector2(0f,(i-1)*_cellH);
                img.sprite = GetRandomSymbol().Sprite;
                _symbImg.Add(img);
            }
        }
        public void StartSpin()
        {
            if (_state != SlotState.Idle)
            {
                return;
            }
            _pendingtarget = null;
            _targetsym = null;
            _curspeed = 0f;
            _spinelapsed = 0f;
            _state = SlotState.Spinning;
        }
        public void StopOn(SymbolData target)
        {
            if(_state == SlotState.Spinning)
            {
                _pendingtarget = target;
            }
        }
        void Update()
        {
            switch(_state)
            {
                case SlotState.Spinning:
                    UpdateSpin(Time.deltaTime);
                    break;
                case SlotState.Stopping:
                    UpdateStop(Time.deltaTime);
                    break;
            }
        }
        private void UpdateSpin(float deltaTime)
        {
            _spinelapsed += deltaTime;
            float acclnprog = _acclntime > 0f ? Mathf.Clamp01(_spinelapsed/_acclntime) : 1f;
            _curspeed = _maxspeed * acclnprog;
            MoveStrip(_curspeed*deltaTime);
        }
        private void UpdateStop(float deltaTime)
        {
            _stopelap += deltaTime;
            float progress = Mathf.Clamp01(_stopelap/_stopdur);
            float easedprog = EaseOutBack(progress, _overshoot);
            MoveStrip((easedprog - _lastprogress)*_stopdist);
            _lastprogress = easedprog;
            if(progress >= 1f)
            {
                SnapToGrid();
            }
        }
        private void MoveStrip(float dist)
        {
            float bottomlim = -_cellH;
            float stripH = _symcount*_cellH;
            foreach(Image img in _symbImg)
            {
                RectTransform symbTransform = img.rectTransform;
                Vector2 posn = symbTransform.anchoredPosition;
                posn.y -=dist;
                while(posn.y < bottomlim)
                {
                    posn.y += stripH;
                    OnSymbolRecycled(img,posn.y);
                }
                symbTransform.anchoredPosition = posn;
            }
        }
        private void OnSymbolRecycled(Image img, float newY)
        {
            bool shouldPlaceTarget = _state == SlotState.Spinning && _pendingtarget != null;
            if (shouldPlaceTarget)
            {
                img.sprite = _pendingtarget.Sprite;
                _pendingtarget = null;
                BeginStop(img.rectTransform, newY);
            }
            else
            {
                img.sprite = GetRandomSymbol().Sprite;
            }
        }
        private void BeginStop(RectTransform targetsym, float targetY)
        {
            _targetsym = targetsym;
            _stopdist = targetY;
            _stopelap = 0f;
            _lastprogress = 0f;
            _stopdur = _stopdist * (_overshoot + 3f) / Mathf.Max(_curspeed,1f);
            _state = SlotState.Stopping;
        }
        private void SnapToGrid()
        {
            float correction = _targetsym.anchoredPosition.y;
            foreach(Image img in _symbImg)
            {
                Vector2 posn = img.rectTransform.anchoredPosition;
                posn.y -= correction;
                img.rectTransform.anchoredPosition = posn;
            }
            _curspeed = 0f;
            _state = SlotState.Idle;
        }
        private static float EaseOutBack(float t, float overshoot)
        {
            float c3 = overshoot + 1f;
            float u = t - 1f;
            return 1f + c3*u*u*u + overshoot*u*u;
        }
        private SymbolData GetRandomSymbol()
        {
            return _sympool[Random.Range(0, _sympool.Count)];
        }
    }

}