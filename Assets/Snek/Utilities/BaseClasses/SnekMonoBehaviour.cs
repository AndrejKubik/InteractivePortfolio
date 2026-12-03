using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Snek.Utilities
{
    /// <summary>
    /// <list type="bullet">MonoBehavior class with prepared Initialization and Validation logic within <c>Awake()</c></list>
    /// <list type="bullet">Assign data/references to variables in <c>Initialize()</c></list>
    /// <list type="bullet">Use <c>FailValidation()</c> in <c>Validate()</c> to disable the GameObject and print a custom error message</list>
    /// </summary>
    public abstract class SnekMonoBehaviour : MonoBehaviour
    {
        protected bool _isValid { get; private set; }
        protected bool _isInitializedOnce { get; private set; }

        private List<SnekEssentialComponentReference> _essentialComponents = new();
        private List<SnekMonoSubcomponent> _subcomponents = new();

        private SnekMonoBehaviour[] _subdependencies = null;

        private Coroutine _initializationProcess = null;

        private bool _isStartingInitialization = false;
        private bool _isValidating = false;

        private class InitializationStartScope : IDisposable
        {
            private readonly SnekMonoBehaviour _component;

            public InitializationStartScope(SnekMonoBehaviour component)
            {
                _component = component;
                _component._isStartingInitialization = true;
            }

            public void Dispose()
            {
                _component._isStartingInitialization = false;
            }
        }

        private class ValidationScope : IDisposable
        {
            private readonly SnekMonoBehaviour _component;

            public ValidationScope(SnekMonoBehaviour component)
            {
                _component = component;
                _component._isValidating = true;
            }

            public void Dispose()
            {
                _component._isValidating = false;
            }
        }

        protected virtual void Awake()
        {
            if (!IsManuallyInitialized() && !IsInitializedInStart())
                StartCoroutine(Initialize(false, false));
        }

        protected virtual void Start()
        {
            if (!IsManuallyInitialized() && IsInitializedInStart())
                StartCoroutine(Initialize(false, false));
        }

        private void FixedUpdate()
        {
            if (_isValid)
                OnFixedUpdate();
        }

        private void Update()
        {
            if (_isValid)
                OnUpdate();
        }

        private void LateUpdate()
        {
            if (_isValid)
                OnLateUpdate();
        }

        private void OnDestroy()
        {
            if (_initializationProcess != null)
                StopCoroutine(_initializationProcess);

            if (_isValid)
                OnDispose();

            foreach (SnekMonoSubcomponent subcomponent in _subcomponents)
                subcomponent.Dispose();
        }

        /// <summary>
        /// <list type="bullet"><c>True</c> = you can completely override the <c>Awake()</c></list>
        /// <list type="bullet"><c>False</c> = you can completely override <c>Start()</c></list> 
        /// </summary>
        protected virtual bool IsInitializedInStart()
        {
            return false;
        }

        protected virtual bool IsManuallyInitialized()
        {
            return this is ISnekInitializableManual;
        }

        public void Initialize<TData>(TData data)
        {
            if (this is ISnekInitializableWithData<TData> initializable)
            {
                initializable.PrepareInitializationData(data);

                _initializationProcess = StartCoroutine(Initialize(true, true));
            }
            else
                Debug.LogError(
                    $"{GetType().Name} is not of type {nameof(ISnekInitializableWithData<TData>)}.\n" +
                    $"Cannot initialize with data.\n" +
                    $"Check if the provided initialization data type is correct.");
        }

        public void Initialize()
        {
            _initializationProcess = StartCoroutine(Initialize(true, false));
        }

        private IEnumerator Initialize(bool isManualInitialization, bool isDataPrepared)
        {
            if (isManualInitialization && IsDataRequiredForInitialization() && !isDataPrepared)
            {
                Debug.LogError(
                    $"This component requires data for initialization, use Initialize(TData data) overload instead.\n" +
                    $"Type: {GetType().Name}");

                yield break;
            }

            _isValid = true;

            using (new InitializationStartScope(this))
                OnInitialize();

            using (new ValidationScope(this))
            {
                ValidateEssentialComponents();
                Validate();
            }

            if (_isValid)
            {
                _subdependencies = GetSubdependencies();

                if (IsUsingSubdependencies())
                {
                    OnInitializeSubdependencies();

                    while (!IsEverySubdependencyInitialized())
                        yield return null;

                    using (new ValidationScope(this))
                        if (!IsEverySubdependencyValid())
                            FailValidation("Not all subdependencies were initialized successfully.");
                }
            }

            if (_isValid)
            {
                OnInitializationSuccess();

                _isInitializedOnce = true;
            }
            else
            {
                Debug.LogError(GetInvalidSetupMessage(), gameObject);

                OnFailValidation();

                gameObject.SetActive(false);
            }
        }

        private bool IsDataRequiredForInitialization()
        {
            return this is ISnekInitializableManual manualInitializable && manualInitializable.IsDataRequiredForInitialization();
        }

        private bool IsUsingSubdependencies()
        {
            return _subdependencies != null && _subdependencies.Length > 0;
        }

        private bool IsEverySubdependencyInitialized()
        {
            if (IsUsingSubdependencies())
                foreach (SnekMonoBehaviour dependency in _subdependencies)
                    if (!dependency._isInitializedOnce)
                        return false;

            return true;
        }

        private bool IsEverySubdependencyValid()
        {
            if (IsUsingSubdependencies())
                foreach (SnekMonoBehaviour dependency in _subdependencies)
                    if (!dependency._isValid)
                        return false;

            return true;
        }

        protected virtual SnekMonoBehaviour[] GetSubdependencies()
        {
            return null;
        }

        protected void InitializeSubcomponent<T>(out T subcomponent) where T : SnekMonoSubcomponent
        {
            subcomponent = new SnekMonoSubcomponent() as T;

            subcomponent.Initialize(this);

            _subcomponents.Add(subcomponent);
        }

        protected void InitializeSubcomponent<T, TData>(out T subcomponent, TData data) where T : SnekMonoSubcomponent, new()
        {
            subcomponent = new T();

            if (subcomponent is ISnekInitializableWithData<TData> initializable)
            {
                initializable.PrepareInitializationData(data);
                subcomponent.Initialize(this);

                _subcomponents.Add(subcomponent);
            }
            else
            {
                subcomponent = null;

                Debug.LogError(
                    $"{typeof(T).Name} is not of type {nameof(ISnekInitializableWithData<TData>)}.\n" +
                    $"Cannot initialize with data.");
            }
        }

        private void ValidateEssentialComponents()
        {
            foreach (SnekEssentialComponentReference essentialComponent in _essentialComponents)
                if (essentialComponent.Reference == null)
                {
                    string componentName = essentialComponent.Type.Name.Nicify();

                    FailValidation($"Cannot find <b>[{componentName}]</b> component.");
                }
        }

        /// <summary>
        /// Use this to check if an Object type reference is populated, works only in <c>Validate()</c> method
        /// </summary>
        protected void ValidateEssentialComponent<T>(T value, string name, bool nicifyName = true) where T : UnityEngine.Object
        {
            if (nicifyName)
                name = name.TrimStart('_').Nicify();

            if (value == null)
                FailValidation($"<b>{name}</b> is not assigned.");
        }

        protected void GetEssentialComponent<T>(out T componentReference, SnekGetComponentContext searchContext = SnekGetComponentContext.Self) where T : Component
        {
            componentReference = searchContext switch
            {
                SnekGetComponentContext.Self => GetComponent<T>(),
                SnekGetComponentContext.Children => GetComponentInChildren<T>(true),
                SnekGetComponentContext.Parents => GetComponentInParent<T>(true),
                _ => GetComponent<T>(),
            };

            if (!_isStartingInitialization)
            {
                Debug.Log(
                    $"Using {nameof(GetEssentialComponent)} outside of {nameof(OnInitialize)} skips the validation of the reference value.\n" +
                    $"This could cause unexpected results, since it is intended to be used within {nameof(OnInitialize)} only.",
                    gameObject);

                return;
            }

            var essentialReference = new SnekEssentialComponentReference(typeof(T), componentReference);

            _essentialComponents.Add(essentialReference);
        }

        /// <summary>
        /// Prints an error message in the console while making sure the <c>OnFailInitialization()</c> instead of <c>OnInitializationSuccess()</c> is called after <c>Validate()</c>, 
        /// </summary>
        protected void FailValidation(string message)
        {
            if (!_isValidating)
            {
                Debug.Log(
                    $"{nameof(FailValidation)} works only when called within {nameof(Validate)}.",
                    gameObject);

                return;
            }

            _isValid = false;

            Debug.LogError($"[{GetType().Name}] {message}", gameObject);
        }

        private string GetInvalidSetupMessage()
        {
            return $"Component setup invalid, disabling game object <b>[{name}]</b>";
        }

        /// <summary>
        /// Use for getting component references through code
        /// </summary>
        protected virtual void OnInitialize() { }

        /// <summary>
        /// Use for checking if data setup is correct, relevant methods for validation: <c>ValidateEssentialComponent()</c>, <c>FailValidation()</c>
        /// </summary>
        protected virtual void Validate() { }

        /// <summary>
        /// Use for custom logic right before GameObject gets disabled in addition to error logs in the developer console
        /// </summary>
        protected virtual void OnFailValidation() { }

        /// <summary>
        /// Use for initializing subdependency SnekMonoBehaviour components, called after validation was successful
        /// </summary>
        protected virtual void OnInitializeSubdependencies() { }

        /// <summary>
        /// Use as the logic entry point instead of Start() or Awake() methods
        /// </summary>
        protected virtual void OnInitializationSuccess() { }

        /// <summary>
        /// Same as built-in FixedUpdate(), just ignored if component is not yet initialized.
        /// </summary>
        protected virtual void OnFixedUpdate() { }

        /// <summary>
        /// Same as built-in Update(), just ignored if component is not yet initialized.
        /// </summary>
        protected virtual void OnUpdate() { }

        /// <summary>
        /// Same as built-in LateUpdate(), just ignored if component is not yet initialized.
        /// </summary>
        protected virtual void OnLateUpdate() { }

        /// <summary>
        /// Called when the component instance(or its game object) is destroyed
        /// </summary>
        protected virtual void OnDispose() { }
    }
}