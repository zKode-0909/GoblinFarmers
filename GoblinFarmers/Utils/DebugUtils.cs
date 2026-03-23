using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace GoblinFarmers.Utils
{
    public static class DebugUtils
    {
        public static void DrawMarkerAtTarget(Vector3 position, float size = 0.35f, float lifetime = 2f)
        {
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * size;

            UnityEngine.Object.Destroy(marker.GetComponent<Collider>());
            UnityEngine.Object.Destroy(marker, lifetime);
        }

        public static void DebugDrawRadius(Vector3 center, float radius, int steps = 30)
        {
            for (int i = 0; i < steps; i++)
            {
                float angle = i * Mathf.PI * 2f / steps;

                Vector3 pos = center + new Vector3(
                    Mathf.Cos(angle),
                    0f,
                    Mathf.Sin(angle)
                ) * radius;

                GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                marker.transform.position = pos;
                marker.transform.localScale = Vector3.one * 0.2f;

                UnityEngine.Object.Destroy(marker, 2f);
            }
        }
    }
}
