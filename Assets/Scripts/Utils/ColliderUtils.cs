using UnityEngine;

namespace Assets.Scripts.Utils
{
    public static class ColliderUtils
    {
        public static void setPoint(this EdgeCollider2D collider, int index, Vector2 newPoint)
        {
            if (collider == null)
            {
                Debug.LogError("EdgeCollider2D组件为空！");
                return;
            }

            if (index < 0 || index >= collider.points.Length)
            {
                Debug.LogError($"索引{index}超出范围，当前共有{collider.points.Length}个点");
                return;
            }

            Vector2[] points = collider.points;
            points[index] = newPoint;
            collider.points = points;
        }
    }
}

