using UnityEngine;
using UnityEditor;

public static class SpritePreview 
{
    public static void Draw(Sprite pSprite, float pHeight = 160f)
    {
        if (pSprite == null) return;

        Rect lArea = GUILayoutUtility.GetRect(0f, pHeight);

        Rect lSource = pSprite.rect;
        Texture2D lTexture = pSprite.texture;

        float lScale = Mathf.Min(lArea.width / lSource.width, lArea.height / lSource.height);
        Rect lTarget = new Rect(lArea.x, lArea.y, lSource.width * lScale, lSource.height * lScale);

        Rect lUV = new Rect(
            lSource.x / lTexture.width,
            lSource.y / lTexture.height,
            lSource.width / lTexture.width,
            lSource.height / lTexture.height
        );
  

        GUI.DrawTextureWithTexCoords(lTarget, lTexture, lUV);
    }
}