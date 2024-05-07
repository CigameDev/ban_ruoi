using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class PolygonScaler : MonoBehaviour
{
    public float scaleRatio = 1f; // The target scale ratio
    public PolygonCollider2D polygonCollider2D; // The PolygonCollider2D component


    [Button]
    // Call this function to scale the PolygonCollider
    public void ScalePolygon()
    {
        if (polygonCollider2D != null)
        {
            // Get the original points of the PolygonCollider2D
            Vector2[] originalPoints = polygonCollider2D.points;
            // Create a new array to hold the scaled points
            Vector2[] scaledPoints = new Vector2[originalPoints.Length];

            // Scale each point of the PolygonCollider2D
            for (int i = 0; i < originalPoints.Length; i++)
            {
                scaledPoints[i] = originalPoints[i] * scaleRatio;
            }

            // Update the polygon's points
            polygonCollider2D.points = scaledPoints;
        }
    }

    public Vector2 moveVector;
    [Button]
    // Call this function to scale the PolygonCollider
    public void MovePolygon()
    {
        if (polygonCollider2D != null)
        {
            // Get the original points of the PolygonCollider2D
            Vector2[] originalPoints = polygonCollider2D.points;
            // Create a new array to hold the scaled points
            Vector2[] scaledPoints = new Vector2[originalPoints.Length];

            // Scale each point of the PolygonCollider2D
            for (int i = 0; i < originalPoints.Length; i++)
            {
                scaledPoints[i] = originalPoints[i] + moveVector;
            }

            // Update the polygon's points
            polygonCollider2D.points = scaledPoints;
        }
    }
}