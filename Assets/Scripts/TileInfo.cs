using UnityEngine;

public class TileInfo : MonoBehaviour
{
    public int x;                // tile x
    public int y;                // tile y
    public bool isObstacle = false;

    MeshRenderer rend;
    Color originalColor;

    void Awake()
    {
        rend = GetComponent<MeshRenderer>(); // get renderer
        if (rend != null)
            originalColor = rend.material.color; // save color
    }

    public void Highlight(Color c)
    {
        if (rend != null)
            rend.material.color = c; // set color
    }

    public void ResetColor()
    {
        if (!isObstacle) // skip obstacle color
        {
            if (rend != null)
                rend.material.color = originalColor; // reset color
        }
    }
}
