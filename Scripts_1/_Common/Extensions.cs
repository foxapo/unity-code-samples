using _Core;
using UnityEngine;

namespace _Common
{
    public static class Extensions
    {
    }

    public static class ItemTypeExtensions
    {
        public static Color GetColor(this ItemType itemType, float alpha = 0.5f)
        {
            Color color = itemType switch
            {
                /* FFC255 */ ItemType.Food => new Color(1f, 0.761f, 0.333f),
                /* FF526E */ ItemType.Medical => new Color(1f, 0.322f, 0.431f),
                /* BBFFA3 */ ItemType.Money => new Color(0.733f, 1f, 0.639f),
                /* 61483F */ ItemType.Tool => new Color(0.38f, 0.282f, 0.247f),
                /* 3CA8FF */ ItemType.Drink => new Color(0.235f, 0.659f, 1f),
                _ => Color.white
            };

            color.a = alpha;
            
            return color;
        }
    }
}