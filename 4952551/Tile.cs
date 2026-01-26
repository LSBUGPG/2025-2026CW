using System.Collections.Generic;
using UnityEngine;

public class Tile
{
    public enum Direction
    {
        UP, DOWN, LEFT, RIGHT
    }

    public enum PosNegType
    {
        POS,
        NEG,
        NONE,
    }

    public Vector2Int mOffset = new Vector2Int(20, 20);

    public int titleSize = 100;

    private Dictionary<(Direction, PosNegType), LineRenderer> mLineRenderers
    = new Dictionary<(Direction, PosNegType), LineRenderer>();

    public static List<Vector2> BezCurve = BezierCurve.PointList2(TempleBezierCurve.templateControlPoints, 0.001f);

    // The original texture from which the tile is created
    private Texture2D mOriginalTexture;

    public Texture2D finalCut { get; private set; }

    public static readonly Color TransparentColor = new Color(0.0f, 0.0f, 0.0f, 0.0f);

    private PosNegType[] mCurveTypes = new PosNegType[4]
    {
        PosNegType.NONE,
        PosNegType.NONE,
        PosNegType.NONE,
        PosNegType.NONE,
    };

    // A 2D boolean array that stores a mask indicating which pixels have been filled

    private bool[,] mVisited;

    // A stack used for the flood fill of the texture algorithm
    private Stack<Vector2Int> mStack = new Stack<Vector2Int>();

    public int xIndex = 0;
    public int yIndex = 0;
    internal static int tileSize;
    internal static int padding;

    public void SetCurveType(Direction dir, PosNegType type)
    {
        mCurveTypes[(int)dir] = type;
    }

    public PosNegType GetCurveType(Direction dir)
    {
        return mCurveTypes[(int)dir];
    }

    public Tile(Texture2D texture)
    {
        mOriginalTexture = texture;
        int padding = mOffset.x;
        int titleSizeWithPadding = 2 * padding + titleSize;

        finalCut = new Texture2D(titleSizeWithPadding, titleSizeWithPadding, TextureFormat.ARGB32, false);

        // Initialize the finalCut texture to be fully transparent
        for (int y = 0; y < finalCut.height; y++)
        {
            for (int x = 0; x < finalCut.width; x++)
            {
                finalCut.SetPixel(x, y, TransparentColor);
            }
        }

    }

    public void Apply()
    {
        FloodFillInit();
        FloodFill();
        finalCut.Apply();
    }

    void FloodFillInit()
    {
        int padding = mOffset.x;
        int titleSizeWithPadding = 2 * padding + titleSize;

        mVisited = new bool[titleSizeWithPadding, titleSizeWithPadding];
        for (int i = 0; i < titleSizeWithPadding; ++i)
        {
            for (int j = 0; j < titleSizeWithPadding; ++j)
            {
                mVisited[i, j] = false;
            }
        }

        List<Vector2> pts = new List<Vector2>();
        for (int i = 0; i < mCurveTypes.Length; ++i)
        {
            pts.AddRange(CreateCurve((Direction)i, mCurveTypes[i]));
        }

        // Now we should have a closed curve 
        for (int i = 0; i < pts.Count; ++i)
        {
            mVisited[(int)pts[i].x, (int)pts[i].y] = true;
        }

        // Start from the center of the tile
        Vector2Int start = new Vector2Int(titleSizeWithPadding / 2, titleSizeWithPadding / 2);

        mVisited[start.x, start.y] = true;
        mStack.Push(start);
    }

    void FloodFill()
    {
        int padding = mOffset.x;
        int width_height = padding * 2 + titleSize;

        while (mStack.Count > 0)
        {
            Vector2Int v = mStack.Pop();

            int xx = v.x;
            int yy = v.y;

            Fill(v.x, v.y);

            int x = xx + 1;
            int y = yy;

            if (x < width_height)
            {
                Color c = finalCut.GetPixel(x, y);
                if (!mVisited[x, y])
                {
                    mVisited[x, y] = true;
                    mStack.Push(new Vector2Int(x, y));
                }
            }

            // check left
            x = xx - 1;
            y = yy;
            if (x > 0)
            {
                Color c = finalCut.GetPixel(x, y);
                if (!mVisited[x, y])
                {
                    mVisited[x, y] = true;
                    mStack.Push(new Vector2Int(x, y));
                }
            }

            // Check up
            x = xx;
            y = yy;

            if (y < width_height)
            {
                Color c = finalCut.GetPixel(x, y);
                if (!mVisited[x, y])
                {
                    mVisited[x, y] = true;
                    mStack.Push(new Vector2Int(x, y));
                }
            }

            // Check down 
            x = xx;
            y = yy - 1;

            if (y < width_height)
            {
                Color c = finalCut.GetPixel(x, y);
                if (!mVisited[x, y])
                {
                    mVisited[x, y] = true;
                    mStack.Push(new Vector2Int(x, y));
                }
            }

        }
    }

    // Add this method to the Tile class to resolve CS0103: The name 'Fill' does not exist in the current context
    private void Fill(int x, int y)
    {
        // Example implementation: fill the pixel at (x, y) with a solid color (e.g., white)
        // You may want to adjust this logic to fit your application's requirements
        finalCut.SetPixel(x, y, Color.white);
    }

    public static LineRenderer CreateLineRenderer(UnityEngine.Color color, float lineWidth = 1.0f)
    {
        GameObject obj = new GameObject();
        LineRenderer lr = obj.AddComponent<LineRenderer>();

        lr.startColor = color;
        lr.endColor = color;
        lr.startWidth = lineWidth;
        lr.endWidth = lineWidth;
        lr.material = new Material(Shader.Find("Sprites/Default"));
        return lr;
    }

    public static void TranslatePoints(List<Vector2> iList, Vector2 offset)
    {
        for (int i = 0; i < iList.Count; i++)
        {
            iList[i] += offset;
        }
    }

    public static void Invert(List<Vector2> iList)
    {
        for (int i = 0; i < iList.Count; i++)
        {
            iList[i] = -iList[i];
        }
    }

    public static void SwapXY(List<Vector2> iList)
    {
        for (int i = 0; i < iList.Count; ++i)
        {
            iList[i] = new Vector2(iList[i].y, iList[i].x);
        }
    }

    public static void InvertY(List<Vector2> iList)
    {
        for (int i = 0; i < iList.Count; i++)
        {
            iList[i] = new Vector2(iList[i].x, -iList[i].y);
        }
    }

    public List<Vector2> CreateCurve(Direction dir, PosNegType type)
    {
        int padding_x = mOffset.x;
        int padding_y = mOffset.y;
        int sw = titleSize;
        int sh = titleSize;

        List<Vector2> pts = new List<Vector2>(BezCurve);
        switch (dir)
        {
            case Direction.UP:
                if (type == PosNegType.POS)
                {
                    TranslatePoints(pts, new Vector2(padding_x, sh + padding_y));
                    return pts;
                }
                else if (type == PosNegType.NEG)
                {
                    InvertY(pts);
                    TranslatePoints(pts, new Vector2(padding_x, -padding_y));
                    return pts;
                }
                else
                {
                    pts.Clear();
                    for (int i = 0; i < 100; ++i)
                    {
                        pts.Add(new Vector2(i + padding_x, padding_y + sh));
                    }
                }
                break;
            case Direction.RIGHT:
                if (type == PosNegType.POS)
                {
                    SwapXY(pts);
                    TranslatePoints(pts, new Vector2(padding_x + sw, padding_y));
                }
                else if (type == PosNegType.NEG)
                {
                    InvertY(pts);
                    SwapXY(pts);
                    TranslatePoints(pts, new Vector2(-padding_x, padding_y));
                }
                else
                {
                    pts.Clear();
                    for (int i = 0; i < 100; ++i)
                    {
                        pts.Add(new Vector2(padding_x + sw, i + padding_y));
                    }
                }
                break;
            case Direction.DOWN:
                if (type == PosNegType.POS)
                {
                    InvertY(pts);
                    TranslatePoints(pts, new Vector2(padding_x, -padding_y));

                }
                else if (type == PosNegType.NEG)
                {
                    TranslatePoints(pts, new Vector2(padding_x, sh + padding_y));
                }
                else
                {
                    pts.Clear();
                    for (int i = 0; i < 100; ++i)
                    {
                        pts.Add(new Vector2(i + padding_x, -padding_y));
                    }
                }
                break;
            case Direction.LEFT:
                if (type == PosNegType.POS)
                {
                    InvertY(pts);
                    SwapXY(pts);
                    TranslatePoints(pts, new Vector2(-padding_x, -padding_y));
                }
                else if (type == PosNegType.NEG)
                {
                    SwapXY(pts);
                    TranslatePoints(pts, new Vector2(-padding_x, padding_y));
                }
                else
                {
                    pts.Clear();
                    for (int i = 0; i < 100; ++i)
                    {
                        pts.Add(new Vector2(-padding_x, i + padding_y));
                    }

                }
                break;
        }
        return pts;
    }

    public void DrawCurve(Direction dir, PosNegType type, UnityEngine.Color color)
    {
        if (!mLineRenderers.ContainsKey((dir, type)))
        {
            mLineRenderers.Add((dir, type), CreateLineRenderer(color));
        }


        LineRenderer lr = mLineRenderers[(dir, type)];
        lr.startColor = color;
        lr.endColor = color;
        lr.gameObject.name = "LineRenderer_" + dir.ToString() + "_" + type.ToString();
        List<Vector2> pts = CreateCurve(dir, type);

        lr.positionCount = pts.Count;
        for (int i = 0; i < pts.Count; ++i)
        {
            lr.SetPosition(i, pts[i]);
        }
    }

    public void HideAllCurves()
    {
        foreach (var item in mLineRenderers)
        {
            item.Value.gameObject.SetActive(false);
        }
    }

    public void DestroyAllCurves()
    {
        foreach (var item in mLineRenderers)
        {
            GameObject.Destroy(item.Value.gameObject);
        }

        mLineRenderers.Clear();
    }
}
