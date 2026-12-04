using System;
using Snek.Utilities;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Snek.GameUI
{
    [UseSnekInspector]
    [RequireComponent(typeof(RectTransform))]
    public class SnekUIMouseScrollInputDispatcher : 
        SnekMonoBehaviour, 
        ISnekInitializableWithData<SnekUIMouseScrollInputDispatcher.Data>, 
        IScrollHandler
    {
        public readonly struct Data
        {
            public readonly Action<PointerEventData> OnScroll;

            public Data(Action<PointerEventData> onScroll)
            {
                OnScroll = onScroll;
            }
        }

        private Action<PointerEventData> _onScroll;

        public void PrepareInitializationData(Data data)
        {
            _onScroll = data.OnScroll;
        }

        protected override void Validate()
        {
            if (_onScroll == null)
                FailValidation("No mouse scroll callback assigned.");
        }

        public void OnScroll(PointerEventData eventData)
        {
            _onScroll.Invoke(eventData);
        }
    }
}
