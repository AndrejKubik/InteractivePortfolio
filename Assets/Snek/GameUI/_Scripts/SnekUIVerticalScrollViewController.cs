using Snek.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Snek.GameUI
{
    [RequireComponent(typeof(ScrollRect))]
    [RequireComponent(typeof(SnekUIPointerInputDispatcher))]
    [RequireComponent(typeof(SnekUIMouseScrollInputDispatcher))]
    [UseSnekInspector]
    public class SnekUIVerticalScrollViewController : SnekMonoBehaviour
    {
        private ScrollRect _scrollRect;
        private SnekUIPointerInputDispatcher _pointerInputDispatcher;
        private SnekUIMouseScrollInputDispatcher _mouseScrollInputDispatcher;

        [SerializeField] private float _scrollSensitivity = 80f;

        private float _scrollRectVelocityY = 0f;

        private bool _isInertiaAllowed = true;

        protected override void OnInitialize()
        {
            GetEssentialComponent(out _scrollRect);
            GetEssentialComponent(out _pointerInputDispatcher);
            GetEssentialComponent(out _mouseScrollInputDispatcher);
        }

        protected override void OnInitializationSuccess()
        {
            _mouseScrollInputDispatcher.Initialize(new SnekUIMouseScrollInputDispatcher.Data(OnMouseScroll));

            _pointerInputDispatcher.OnDragBegin += OnScrollViewDragBegin;
            _pointerInputDispatcher.OnVerticalDragUpdate += MoveScrollViewVertically;
        }

        protected override void OnDispose()
        {
            _pointerInputDispatcher.OnDragBegin -= OnScrollViewDragBegin;
            _pointerInputDispatcher.OnVerticalDragUpdate -= MoveScrollViewVertically;
        }

        protected override void OnUpdate()
        {
            if (_pointerInputDispatcher.IsDragging || !_isInertiaAllowed)
                return;

            ApplyVerticalInertiaToScrollRectVelocity();
            MoveScrollViewVertically(_scrollRectVelocityY * Time.deltaTime);
        }

        private void OnScrollViewDragBegin(PointerEventData data)
        {
            _scrollRectVelocityY = 0f;
        }

        public void MoveScrollViewVertically(float deltaY)
        {
            RectTransform scrollRectContent = _scrollRect.content;

            float maxY = Mathf.Max(0f, scrollRectContent.rect.height - _scrollRect.viewport.rect.height);

            Vector2 newScrollPosition = scrollRectContent.anchoredPosition;
            newScrollPosition.y = Mathf.Clamp(newScrollPosition.y + deltaY, 0f, maxY);

            scrollRectContent.anchoredPosition = newScrollPosition;

            if (newScrollPosition.y <= 0f || newScrollPosition.y >= maxY)
                _scrollRectVelocityY = 0f;
            else
                _scrollRectVelocityY = deltaY / Time.deltaTime;
        }

        private void ApplyVerticalInertiaToScrollRectVelocity()
        {
            _scrollRectVelocityY = Mathf.Lerp(_scrollRectVelocityY, 0f, Time.deltaTime * 7.5f);
        }

        private void OnMouseScroll(PointerEventData eventData)
        {
            _scrollRectVelocityY -= eventData.scrollDelta.y * _scrollSensitivity;
        }

        public void AllowInertia(bool newState)
        {
            _isInertiaAllowed = newState;
        }
    }
}
