using System;
using Snek.EndlessCarousel;
using SnekEditor.GUIUtilities;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

namespace SnekEditor.EndlessCarousel
{
    [CustomEditor(typeof(SnekEndlessCarousel), true)]
    public class SnekEndlessCarouselInspector : SnekMonoBehaviourInspectorCustom<SnekEndlessCarousel>
    {
        private SnekEndlessCarousel _endlessCarousel;
        private SnekEndlessCarouselElementContainer _elementContainer;

        private GridLayoutGroup _gridLayoutGroup;
        private ContentSizeFitter _contentSizeFitter;

        private SerializedProperty sp_ElementContainer;
        private SerializedProperty sp_ElementWidth;
        private SerializedProperty sp_ElementHeight;
        private SerializedProperty sp_ElementSpacing;
        private SerializedProperty sp_IsUsingInertia;
        private SerializedProperty sp_InertiaStopSpeed;

        private SnekObjectField<SnekEndlessCarouselElementContainer> field_elementContainer;
        private SnekInputField field_elementWidth;
        private SnekInputField field_elementHeight;
        private SnekInputField field_elementSpacing;
        private SnekBoolField field_IsUsingIntertia;
        private SnekInputField field_InertiaStopSpeed;

        private Action _onPropertiesChanged;

        protected override void OnCreateInspectorInstance()
        {
            _endlessCarousel = GetSelectedComponent();

            sp_ElementContainer = GetProperty(nameof(_endlessCarousel.ElementContainer));
            sp_ElementWidth = GetProperty(nameof(_endlessCarousel.ElementWidth));
            sp_ElementHeight = GetProperty(nameof(_endlessCarousel.ElementHeight));
            sp_ElementSpacing = GetProperty(nameof(_endlessCarousel.ElementSpacing));
            sp_IsUsingInertia = GetProperty(nameof(_endlessCarousel.IsUsingInertia));
            sp_InertiaStopSpeed = GetProperty(nameof(_endlessCarousel.InertiaStopSpeed));

            field_elementContainer = new SnekObjectField<SnekEndlessCarouselElementContainer>(sp_ElementContainer, "Element Container", true);
            field_elementWidth = new SnekInputField(sp_ElementWidth, "Width", false, 0f);
            field_elementHeight = new SnekInputField(sp_ElementHeight, "Height", false, 0f);
            field_elementSpacing = new SnekInputField(sp_ElementSpacing, "Spacing", false, 0f);
            field_IsUsingIntertia = new SnekBoolField(sp_IsUsingInertia, "Use Inertia");
            field_InertiaStopSpeed = new SnekInputField(sp_InertiaStopSpeed, "Inertia Stop Speed", false, 0f);

            Undo.undoRedoPerformed += TrySyncAllData;

            InitializeDependencies();

            if (_elementContainer)
                TrySyncAllData();
        }

        private void OnDisable()
        {
            Undo.undoRedoPerformed -= TrySyncAllData;
        }

        protected override void DrawContent()
        {
            DrawElementContainerField();

            GUILayout.Space(10f);

            if (!_elementContainer)
            {
                SnekGUILayout.DrawAlertMessage("No element container assigned.");

                return;
            }

            using (new EditorGUI.DisabledScope(Application.isPlaying))
                DrawLayoutSettings();

            GUILayout.Space(10f);

            DrawInertiaSettings();
        }

        private void DrawLayoutSettings()
        {
            using (new SnekGUISectionScope("Layout Settings", _sectionHeaderStyle, _sectionStyle))
            {
                using (new SnekGUIHorizontalScope())
                {
                    DrawElementWidthField();
                    DrawElementHeightField();
                    DrawElementSpacingField();
                }
            }
        }

        private void DrawInertiaSettings()
        {
            using (new SnekGUIHorizontalScope(SnekGUIScopeAnchor.Center))
            {
                field_IsUsingIntertia.Draw();

                GUILayout.Space(10f);

                if (sp_IsUsingInertia.boolValue == true)
                    field_InertiaStopSpeed.DrawHorizontal();
            }
        }

        protected override void OnPropertiesChange()
        {
            _onPropertiesChanged?.Invoke();
            _onPropertiesChanged = null;
        }

        private void DrawElementContainerField()
        {
            using (var propertyScope = new SnekPropertyFieldScope(sp_ElementContainer))
            {
                field_elementContainer.DrawHorizontal();

                if (propertyScope.IsValueChanged())
                    _onPropertiesChanged += InitializeDependencies;
            }
        }

        private void DrawElementWidthField()
        {
            using (var propertyScope = new SnekPropertyFieldScope(sp_ElementWidth))
            {
                field_elementWidth.DrawVertical();

                if (propertyScope.IsValueChanged())
                    _onPropertiesChanged += SyncCellSize;
            }
        }

        private void DrawElementHeightField()
        {
            using (var propertyScope = new SnekPropertyFieldScope(sp_ElementHeight))
            {
                field_elementHeight.DrawVertical();

                if (propertyScope.IsValueChanged())
                    _onPropertiesChanged += SyncCellSize;
            }
        }

        private void DrawElementSpacingField()
        {
            using (var propertyScope = new SnekPropertyFieldScope(sp_ElementSpacing))
            {
                field_elementSpacing.DrawVertical();

                if (propertyScope.IsValueChanged())
                    _onPropertiesChanged += SyncElementSpacingAndPadding;
            }
        }

        private void InitializeDependencies()
        {
            _elementContainer = _endlessCarousel.ElementContainer;

            if (!_elementContainer)
                return;

            _elementContainer.TryGetComponent(out _gridLayoutGroup);
            _elementContainer.TryGetComponent(out _contentSizeFitter);
        }

        private void SyncGridLayoutGroupValues()
        {
            if (!IsElementSizeSynced())
                SyncCellSize();

            if (!IsElementSpacingSynced() || !IsElementPaddingSynced())
                SyncElementSpacingAndPadding();
        }

        private bool IsElementSizeSynced()
        {
            Vector2 correctElementSize = new Vector2(
                _endlessCarousel.ElementWidth,
                _endlessCarousel.ElementHeight);

            return _gridLayoutGroup.cellSize == correctElementSize;
        }

        private bool IsElementSpacingSynced()
        {
            return _gridLayoutGroup.spacing.x == _endlessCarousel.ElementSpacing;
        }

        private bool IsElementPaddingSynced()
        {
            RectOffset correctPadding = SnekGUIUtility.Get2DPadding(_endlessCarousel.ElementSpacing, 0);

            return SnekGUIUtility.IsRectOffsetEqual(_gridLayoutGroup.padding, correctPadding);
        }

        private void TrySyncAllData()
        {
            if (Application.isPlaying)
                return;

            if (!IsContentSizeFitterDataSynced())
                SyncContentSizeFitterData();

            if (!IsBaseGridLayoutGroupDataSynced())
                SyncBaseGridLayoutGroupData();

            SyncGridLayoutGroupValues();
        }

        private void SyncElementSpacingAndPadding()
        {
            _gridLayoutGroup.spacing = new Vector2(_endlessCarousel.ElementSpacing, 0);
            _gridLayoutGroup.padding = SnekGUIUtility.Get2DPadding(_endlessCarousel.ElementSpacing, 0);

            EditorUtility.SetDirty(_gridLayoutGroup);
        }

        private void SyncCellSize()
        {
            _gridLayoutGroup.cellSize = new Vector2(
                _endlessCarousel.ElementWidth,
                _endlessCarousel.ElementHeight);

            EditorUtility.SetDirty(_gridLayoutGroup);
        }

        private void SyncBaseGridLayoutGroupData()
        {
            if (IsBaseGridLayoutGroupDataSynced())
                return;

            _gridLayoutGroup.startCorner = GridLayoutGroup.Corner.UpperLeft;
            _gridLayoutGroup.startAxis = GridLayoutGroup.Axis.Horizontal;
            _gridLayoutGroup.childAlignment = TextAnchor.MiddleLeft;
            _gridLayoutGroup.constraint = GridLayoutGroup.Constraint.FixedRowCount;
            _gridLayoutGroup.constraintCount = 1;

            EditorUtility.SetDirty(_gridLayoutGroup);
        }

        private bool IsBaseGridLayoutGroupDataSynced()
        {
            return _gridLayoutGroup.startCorner == GridLayoutGroup.Corner.UpperLeft
                && _gridLayoutGroup.startAxis == GridLayoutGroup.Axis.Horizontal
                && _gridLayoutGroup.childAlignment == TextAnchor.MiddleLeft
                && _gridLayoutGroup.constraint == GridLayoutGroup.Constraint.FixedRowCount
                && _gridLayoutGroup.constraintCount == 1;
        }

        private void SyncContentSizeFitterData()
        {
            _contentSizeFitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            _contentSizeFitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

            EditorUtility.SetDirty(_contentSizeFitter);
        }

        private bool IsContentSizeFitterDataSynced()
        {
            return _contentSizeFitter.horizontalFit == ContentSizeFitter.FitMode.PreferredSize
                && _contentSizeFitter.verticalFit == ContentSizeFitter.FitMode.PreferredSize;
        }
    }
}