using System;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Snek.GameUI
{
    [UseSnekInspector]
    [RequireComponent(typeof(RectTransform))]
    public partial class SnekUIPointerInputDispatcher : SnekMonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
    {
        public bool IsDragging { get; private set; }

        private DragInputType _currentDragType = DragInputType.None;

        private Vector2 _currentPointerPosition;
        private Vector2 _lastPointerPosition;

        public event Action<PointerEventData> OnDragBegin;

        public delegate void OnDragUpdateEvent(Vector2 dragDelta);
        public event OnDragUpdateEvent OnDragUpdate;

        public delegate void OnPerAxisDragUpdateEvent(float dragDelta);
        public event OnPerAxisDragUpdateEvent OnHorizontalDragUpdate;
        public event OnPerAxisDragUpdateEvent OnVerticalDragUpdate;

        public event Action<PointerEventData> OnDragEnd;

        public void OnBeginDrag(PointerEventData eventData)
        {
            IsDragging = true;

            _lastPointerPosition = eventData.position;
            _currentPointerPosition = eventData.position;

            OnDragBegin?.Invoke(eventData);
        }

        public void OnDrag(PointerEventData eventData)
        {
            _currentPointerPosition = eventData.position;
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            IsDragging = false;

            OnDragEnd?.Invoke(eventData);
        }

        protected override void OnUpdate()
        {
            if (!IsDragging)
            {
                _currentDragType = DragInputType.None;

                return;
            }

            Vector2 dragDelta = _currentPointerPosition - _lastPointerPosition;

            _lastPointerPosition = _currentPointerPosition;

            if (dragDelta.sqrMagnitude <= 0f)
                return;

            OnDragUpdate?.Invoke(dragDelta);

            if (OnVerticalDragUpdate != null || OnHorizontalDragUpdate != null)
                HandlePerAxisDragInput(dragDelta);
        }

        private void HandlePerAxisDragInput(Vector2 dragDelta)
        {
            float deltaX = dragDelta.x;
            float deltaY = dragDelta.y;

            switch (_currentDragType)
            {
                default:
                case DragInputType.None:

                    float dragDistanceX = Mathf.Abs(deltaX);
                    float dragDistanceY = Mathf.Abs(deltaY);

                    if (dragDistanceX > 0f && dragDistanceX > dragDistanceY)
                        _currentDragType = DragInputType.Horizontal;
                    else if (dragDistanceY > 0f && dragDistanceY > dragDistanceX)
                        _currentDragType = DragInputType.Vertical;

                    break;

                case DragInputType.Horizontal:

                    if (!Mathf.Approximately(deltaX, 0f))
                        OnHorizontalDragUpdate?.Invoke(deltaX);

                    break;

                case DragInputType.Vertical:

                    if (!Mathf.Approximately(deltaY, 0f))
                        OnVerticalDragUpdate?.Invoke(deltaY);

                    break;
            }
        }
    }
}
