using System.Collections.Generic;
using UnityEngine;

public class Bezier : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public List<Vector2> controlPoints = new List<Vector2>
    {
        new Vector2(-5.0f, -5.0f),
        new Vector2(0.0f, 2.0f),
        new Vector2(5.0f, -2.0f)
    };

    // Reference to the point perfab
    // as it represents each control point
    public GameObject PointPrefab;

    // Also will be using the LineRenderer component to show the straight lines
    // connecting to these control points as well as the Bezier curve itself
    LineRenderer[] mLineRenderers = null;

    // Keep track of the instantiated control point game objects
    List<GameObject> mPointGameObjects = new List<GameObject>();

    // Store the properties of the line
    public float LineWidth;
    public Color LineColor = new Color(0.5f, 0.5f, 0.5f, 0.8f);
    public Color BezierCurveColor = new Color(0.5f, 0.6f, 0.8f, 0.8f);

    // Create a function to create a line renderer
    private LineRenderer CreateLine()
    {
        GameObject obj = new GameObject();
        LineRenderer lr = obj.AddComponent<LineRenderer>();
        lr.material = new Material(Shader.Find("Sprites/Default"));
        lr.startColor = LineColor;
        lr.endColor = LineColor;
        lr.startWidth = LineWidth;
        lr.endWidth = LineWidth;
        return lr;

    }
    private void Start()
    {
        // Create the actual lines 
        mLineRenderers = new LineRenderer[2];
        mLineRenderers[0] = CreateLine();
        mLineRenderers[1] = CreateLine();

        // Set the name of the lines to be distingushed in the hierarchy
        mLineRenderers[0].gameObject.name = "LineRenderer_obj_0";
        mLineRenderers[1].gameObject.name = "LineRenderer_obj_1";

        // Create the instances of the control points 
        for (int i = 0; i < controlPoints.Count; i++)
        {
            GameObject obj = Instantiate(PointPrefab, controlPoints[i], Quaternion.identity);
            obj.name = "ControlPoint_" + i.ToString();
            mPointGameObjects.Add(obj);
        }

    }

    private void Update()
    {
        LineRenderer lineRenderer = mLineRenderers[0];
        LineRenderer curveRenderer = mLineRenderers[1];

        List<Vector2> pts = new List<Vector2>();
        for (int i = 0; i < mPointGameObjects.Count; i++)
        {
            pts.Add(mPointGameObjects[i].transform.position);
        }

        lineRenderer.positionCount = pts.Count;
        for (int i = 0; i < pts.Count; i++)
        {
            lineRenderer.SetPosition(i, pts[i]);
        }

        curveRenderer.startColor = BezierCurveColor;
        curveRenderer.endColor = BezierCurveColor;

        List<Vector2> curve = BezierCurve.PointList2(pts, 0.01f);
        curveRenderer.positionCount = curve.Count;


        for (int i = 0; i < curve.Count; i++)
        {
            curveRenderer.SetPosition(i, curve[i]);
        }
    }

}
