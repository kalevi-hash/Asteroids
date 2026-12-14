using UnityEngine;

// Se crea al generar cada mejora. No usa triggers porque los enemigos
// interpretan cualquier trigger como un impacto de proyectil.
public class PowerUp : MonoBehaviour
{
    public enum Kind { Triple, Shield }
    static readonly Sprite[][] frames = new Sprite[2][];
    static Sprite bubble;
    SpriteRenderer visual;
    Kind kind;
    float age;

    public static void Spawn(Kind type, float x)
    {
        var item = new GameObject(type.ToString()).AddComponent<PowerUp>();
        item.transform.position = new Vector3(x, 5.4f, 0);
        item.kind = type;
        item.visual = item.gameObject.AddComponent<SpriteRenderer>();
        item.visual.sortingOrder = 15;
        if (frames[(int)type] == null || !frames[(int)type][0])
        {
            var sprites = new Sprite[8];
            for (int i = 0; i < sprites.Length; i++)
                sprites[i] = Draw(type, i, false);
            frames[(int)type] = sprites;
        }
        item.visual.sprite = frames[(int)type][0];
    }

    void Update()
    {
        age += Time.deltaTime;
        transform.Translate(Vector3.down * (1.55f * Time.deltaTime));
        visual.sprite = frames[(int)kind][(int)(age * 10) % 8];
        if (transform.position.y < -5.5f || GameManager.GetInstance().IsGameOver())
        {
            Destroy(gameObject);
            return;
        }
        var ship = GameObject.FindWithTag("Player");
        if (ship && (ship.transform.position - transform.position).sqrMagnitude <= 0.25f
            && ship.GetComponent<ShipController>().Collect(kind))
            Destroy(gameObject);
    }

    public static GameObject CreateShield(Transform ship)
    {
        if (!bubble) bubble = Draw(Kind.Shield, 0, true);
        var ring = new GameObject("Barrera");
        ring.transform.SetParent(ship, false);
        var renderer = ring.AddComponent<SpriteRenderer>();
        renderer.sprite = bubble;
        renderer.sortingOrder = 16;
        return ring;
    }

    // Pixel art de 33 x 33. Dos destellos recorren el borde en ocho fotogramas.
    static Sprite Draw(Kind type, int frame, bool barrier)
    {
        var tex = new Texture2D(33, 33, TextureFormat.RGBA32, false);
        tex.filterMode = FilterMode.Point;
        tex.wrapMode = TextureWrapMode.Clamp;
        Color accent = type == Kind.Triple ? new Color32(255, 178, 38, 255)
                                          : new Color32(48, 239, 255, 255);
        float angle = frame * Mathf.PI / 8;
        for (int y = -16; y <= 16; y++)
        for (int x = -16; x <= 16; x++)
        {
            float r = Mathf.Sqrt(x*x + y*y);
            int a = Mathf.Abs(x);
            Color c = Color.clear;
            if (r <= 16)
            {
                c = barrier ? new Color(0, .85f, 1, .14f) : (Color)new Color32(9, 18, 46, 255);
                if (r > 13.5f)
                    c = Mathf.Abs(x*Mathf.Sin(angle) - y*Mathf.Cos(angle)) < 4 ? Color.white : accent;
                else if (!barrier)
                {
                    bool arrow = (a <= 1 && y >= -6 && y <= 9) ||
                        (y >= 5 && a <= 9-y) ||
                        (y >= -5 && y <= 4 && Mathf.Abs(a-7-y/3) <= 1) ||
                        (y >= 1 && y <= 4 && a >= y+4 && a <= 9);
                    bool shield = y >= -9 && y <= 7 && a <= Mathf.Min(8, y+9)
                        && (a >= 6 || y >= 5 || a >= y+6);
                    if (type == Kind.Triple ? arrow : shield) c = Color.white;
                }
            }
            tex.SetPixel(x+16, y+16, c);
        }
        tex.Apply(false, true);
        return Sprite.Create(tex, new Rect(0,0,33,33), Vector2.one * .5f, barrier ? 36 : 50, 0, SpriteMeshType.FullRect);
    }
}
