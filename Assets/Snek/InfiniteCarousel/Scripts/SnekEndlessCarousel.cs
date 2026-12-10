using System;
using System.Collections.Generic;
using Snek.GameUI;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Snek.EndlessCarousel
{
    [UseSnekInspector]
    [RequireComponent(typeof(RectTransform))]
    [RequireComponent(typeof(SnekUIPointerInputDispatcher))]
    public class SnekEndlessCarousel : SnekMonoBehaviour
    {
        protected RectTransform _rectTransform;
        protected SnekUIPointerInputDispatcher _pointerInputDispatcher;

        public SnekEndlessCarouselElementContainer ElementContainer;
        public float ElementWidth = 200f;
        public float ElementHeight = 200f;
        public int ElementSpacing = 10;

        public bool IsUsingInertia = false;
        public float InertiaStopSpeed = 5f;

        private List<ISnekEndlessCarouselElement> _elements;

        private float _inertiaVelocity = 0f;

        public delegate void OnDragUpdateEvent(float dragDelta);
        public event OnDragUpdateEvent OnHorizontalDrag;
        public event OnDragUpdateEvent OnVerticalDrag;

        protected override void OnInitialize()
        {
            GetEssentialComponent(out _rectTransform);
            GetEssentialComponent(out _pointerInputDispatcher);
        }

        protected override void Validate()
        {
            ValidateEssentialComponent(ElementContainer, nameof(ElementContainer));
        }

        protected override void OnInitializationSuccess()
        {
            FindAllElements();

            ElementContainer.Initialize(new SnekEndlessCarouselElementContainer.Data(
                IsScrollingRequired(),
                ElementWidth,
                ElementHeight));

            _pointerInputDispatcher.OnDragBegin += OnDragBegin;
            _pointerInputDispatcher.OnHorizontalDragUpdate += OnHorizontalDragUpdate;
            _pointerInputDispatcher.OnVerticalDragUpdate += OnVerticalDragUpdate;
        }

        protected override void OnDispose()
        {
            _pointerInputDispatcher.OnDragBegin -= OnDragBegin;
            _pointerInputDispatcher.OnHorizontalDragUpdate -= OnHorizontalDragUpdate;
            _pointerInputDispatcher.OnVerticalDragUpdate -= OnVerticalDragUpdate;
        }

        private void OnDragBegin(PointerEventData data)
        {
            _inertiaVelocity = 0f;
        }

        private void OnHorizontalDragUpdate(float dragDelta)
        {
            OnHorizontalDrag?.Invoke(dragDelta);

            if (!IsScrollingAllowed())
                return;

            MoveElementsHorizontally(dragDelta);
            ApplyDragToInertiaVelocity(new Vector2(dragDelta, 0f));
        }

        private void OnVerticalDragUpdate(float dragDelta)
        {
            OnVerticalDrag?.Invoke(dragDelta);
        }

        protected override void OnUpdate()
        {
            if (IsUsingInertia && !_pointerInputDispatcher.IsDragging && IsScrollingAllowed())
                MoveElementsByInertia();
            else
                _inertiaVelocity = 0f;
        }

        private void MoveElementsByInertia()
        {
            MoveElementsHorizontally(_inertiaVelocity * Time.deltaTime);
            ReduceInertiaVelocity();
        }

        public bool IsDragging()
        {
            return _pointerInputDispatcher.IsDragging;
        }

        private void FindAllElements()
        {
            ISnekEndlessCarouselElement[] elements = ElementContainer.GetComponentsInChildren<ISnekEndlessCarouselElement>(true);

            _elements = new List<ISnekEndlessCarouselElement>(elements);
        }

        public bool IsEmpty()
        {
            return _elements == null || _elements.Count < 1;
        }

        public bool IsScrollingAllowed()
        {
            return !IsEmpty() && IsScrollingRequired();
        }

        public bool IsScrollingRequired()
        {
            float totalRequiredElementWidth = _elements.Count * ElementWidth;
            float totalRequiredElementSpacing = (_elements.Count - 1) * ElementSpacing; //spacing is only in-between elements, so its not needed after the last element
            float totalPadding = ElementSpacing * 2f;

            float totalRequiredWidth = totalRequiredElementWidth + totalRequiredElementSpacing + totalPadding;

            return _rectTransform.rect.width - totalRequiredWidth < 0f;
        }

        private void ApplyDragToInertiaVelocity(Vector2 dragDelta)
        {
            _inertiaVelocity = dragDelta.x / Time.deltaTime;
        }

        private void ReduceInertiaVelocity()
        {
            _inertiaVelocity = Mathf.Lerp(_inertiaVelocity, 0f, Time.deltaTime * InertiaStopSpeed);
        }

        private void MoveElementsHorizontally(float positionOffset)
        {
            float loopBoundOffset = ElementWidth / 2f + ElementSpacing;

            if (positionOffset > 0f)
                MoveElementsRight(positionOffset, ElementContainer.GetTotalWidth() - loopBoundOffset);
            else if (positionOffset < 0f)
                MoveElementsLeft(positionOffset, -loopBoundOffset);
        }

        private void MoveElementsRight(float positionOffset, float loopTriggerPositionX)
        {
            ISnekEndlessCarouselElement loopInitiatorElement = null;

            for (int i = _elements.Count - 1; i >= 0; i--)
            {
                ISnekEndlessCarouselElement element = _elements[i];
                RectTransform rectTransform = element.GetRectTransform();

                Vector2 currentPosition = rectTransform.anchoredPosition;
                Vector2 targetPosition = currentPosition;

                targetPosition.x += positionOffset;

                if (loopInitiatorElement != null)
                {
                    rectTransform.anchoredPosition = targetPosition;

                    continue;
                }

                if (targetPosition.x > loopTriggerPositionX)
                    loopInitiatorElement = element;

                rectTransform.anchoredPosition = targetPosition;
            }

            if (loopInitiatorElement != null)
                LoopElementRight(loopInitiatorElement);
        }

        private void MoveElementsLeft(float positionOffset, float loopTriggerPositionX)
        {
            ISnekEndlessCarouselElement loopInitiatorElement = null;

            for (int i = 0; i < _elements.Count; i++)
            {
                ISnekEndlessCarouselElement element = _elements[i];
                RectTransform rectTransform = element.GetRectTransform();

                Vector2 currentPosition = rectTransform.anchoredPosition;
                Vector2 targetPosition = currentPosition;

                targetPosition.x += positionOffset;

                if (loopInitiatorElement != null)
                {
                    rectTransform.anchoredPosition = targetPosition;

                    continue;
                }

                if (targetPosition.x < loopTriggerPositionX)
                    loopInitiatorElement = element;

                rectTransform.anchoredPosition = targetPosition;
            }

            if (loopInitiatorElement != null)
                LoopElementLeft(loopInitiatorElement);
        }

        private void LoopElementLeft(ISnekEndlessCarouselElement element)
        {
            RectTransform rectTransform = element.GetRectTransform();
            RectTransform rightMostTransform = _elements[^1].GetRectTransform();

            Vector2 targetPosition = rightMostTransform.anchoredPosition;
            targetPosition.x += ElementWidth + ElementSpacing;

            rectTransform.anchoredPosition = targetPosition;

            _elements.Remove(element);
            _elements.Add(element);
        }

        private void LoopElementRight(ISnekEndlessCarouselElement element)
        {
            RectTransform rectTransform = element.GetRectTransform();
            RectTransform leftMostTransform = _elements[0].GetRectTransform();

            Vector2 targetPosition = leftMostTransform.anchoredPosition;
            targetPosition.x -= ElementWidth + ElementSpacing;

            rectTransform.anchoredPosition = targetPosition;

            _elements.Remove(element);
            _elements.Insert(0, element);
        }
    }
}