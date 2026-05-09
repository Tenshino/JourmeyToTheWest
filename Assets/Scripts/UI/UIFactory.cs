using UnityEngine;
using UnityEngine.UI;

namespace JourneyToTheWest.UI
{
    public static class UIFactory
    {
        public static GameObject CreatePanel(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax, Color color)
        {
            var go = GetOrCreateChild(parent, name);
            var rect = GetOrAddComponent<RectTransform>(go);
            rect.anchorMin = anchorMin;
            rect.anchorMax = anchorMax;
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;

            var image = GetOrAddComponent<Image>(go);
            image.color = color;
            return go;
        }

        public static Text CreateText(Transform parent, string name, int fontSize, TextAnchor alignment)
        {
            var go = GetOrCreateChild(parent, name);
            var rect = GetOrAddComponent<RectTransform>(go);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(12f, 8f);
            rect.offsetMax = new Vector2(-12f, -8f);

            var text = GetOrAddComponent<Text>(go);
            text.font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            text.fontSize = fontSize;
            text.alignment = alignment;
            text.horizontalOverflow = HorizontalWrapMode.Wrap;
            text.verticalOverflow = VerticalWrapMode.Overflow;
            text.color = Color.white;
            return text;
        }

        public static Button CreateButton(Transform parent, string name, string label, Vector2 anchorMin, Vector2 anchorMax)
        {
            var go = CreatePanel(parent, name, anchorMin, anchorMax, new Color(0.22f, 0.22f, 0.26f, 0.92f));
            var button = GetOrAddComponent<Button>(go);
            var colors = button.colors;
            colors.normalColor = new Color(1f, 1f, 1f, 1f);
            colors.highlightedColor = new Color(0.95f, 0.9f, 0.7f, 1f);
            button.colors = colors;

            var labelText = CreateText(go.transform, "Label", 18, TextAnchor.MiddleCenter);
            labelText.text = label;
            return button;
        }

        private static GameObject GetOrCreateChild(Transform parent, string name)
        {
            var child = parent.Find(name);
            if (child != null)
                return child.gameObject;

            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            return go;
        }

        private static T GetOrAddComponent<T>(GameObject gameObject) where T : Component
        {
            if (!gameObject.TryGetComponent<T>(out var component))
            {
                component = gameObject.AddComponent<T>();
            }

            return component;
        }
    }
}
