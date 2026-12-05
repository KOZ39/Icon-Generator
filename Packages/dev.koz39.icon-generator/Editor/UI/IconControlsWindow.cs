using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace KOZ39.IconGenerator
{
    internal sealed class IconControlsWindow : EditorWindow
    {
        private const float Width = 340;

        private IconGeneratorLocalization _localization;

        internal static void Open(string title) => GetWindow<IconControlsWindow>(false, title);

        internal static void RebuildOpenWindow()
        {
            if (HasOpenInstances<IconControlsWindow>())
            {
                GetWindow<IconControlsWindow>(false, null, false).Rebuild();
            }
        }

        public void CreateGUI() => Rebuild();

        private void Rebuild()
        {
            _localization ??= new();
            _localization.Reload();
            titleContent = new(Text("titles.Controls"));
            var root = rootVisualElement;
            root.Clear();
            root.AddToClassList("icon-controls");
            var style = AssetDatabase.LoadAssetAtPath<StyleSheet>(
                $"{IconGeneratorPackageInfo.AssetPath}/Editor/UI/IconControlsWindow.uss"
            );

            if (style != null && !root.styleSheets.Contains(style))
            {
                root.styleSheets.Add(style);
            }

            var table = new VisualElement();
            table.AddToClassList("controls-table");
            AddRow(table, Text("labels.Input"), Text("labels.Action"))
                .AddToClassList("table-header");
            AddGroup(table, Text("titles.Preview"));
            AddRow(table, Text("controls.MiddleButtonDrag"), Text("controls.Pan"));
            AddRow(table, Text("controls.RightButtonDrag"), Text("controls.Rotate"));
            AddRow(table, Text("controls.ScrollWheel"), Text("controls.Zoom"));
            AddRow(table, Text("controls.DoubleClick"), Text("controls.ResetPanZoom"));
            AddRow(table, Text("controls.ShiftDrag"), Text("controls.FineAdjustment"));
            AddGroup(table, Text("titles.Sources"));
            AddRow(table, Text("controls.CtrlShiftClick"), Text("controls.SelectMultiple"));
            AddRow(table, "Space", Text("controls.ToggleCheckboxes"));
            AddRow(table, Text("controls.RightClick"), Text("controls.ItemMenu"));
            root.Add(table);
            table.RegisterCallback<GeometryChangedEvent>(_ => FitToTable(table));
        }

        private string Text(string key) => _localization.Text(key);

        private void FitToTable(VisualElement table)
        {
            minSize = new(Width, table.layout.yMax + rootVisualElement.resolvedStyle.paddingBottom);
        }

        private static VisualElement AddRow(VisualElement table, string input, string action)
        {
            var row = new VisualElement();
            row.AddToClassList("table-row");
            var inputLabel = new Label(input);
            inputLabel.AddToClassList("table-input");
            row.Add(inputLabel);
            var actionLabel = new Label(action);
            actionLabel.AddToClassList("table-action");
            row.Add(actionLabel);
            table.Add(row);

            return row;
        }

        private static void AddGroup(VisualElement table, string title)
        {
            var group = new Label(title);
            group.AddToClassList("table-group");
            table.Add(group);
        }
    }
}
