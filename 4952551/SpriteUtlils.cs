using UnityEngine;

public class SpriteUtils 
{
    public static Sprite CreateSpriteFreeTexture2D(
        Texture2D spriteTexture,
        int x,
        int y,
        int w,
        int h,
        float pixelPerUnit = 1.0f,
        SpriteMeshType spriteType = SpriteMeshType.Tight)
    {
        Sprite newSprite = Sprite.Create(
            spriteTexture,
            new Rect(x, y, w, h),
            new Vector2(0.5f, 0.5f),
            pixelPerUnit,
            0,
            spriteType);
        return newSprite;
    }

    public static Texture2D LoadTexture(string resourcePath)
    {
        Texture2D tex = Resources.Load<Texture2D>(resourcePath);
        return tex;
    }
}
