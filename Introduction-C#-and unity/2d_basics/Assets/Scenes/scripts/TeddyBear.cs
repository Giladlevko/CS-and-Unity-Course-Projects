using UnityEngine;

public class TeddyBear : MonoBehaviour
{
    public Vector2 size_mult = new Vector2(1,1);
    /// <summary>
    /// Makes the bear size_mult times as large
    /// </summary>
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Vector2 new_scale = transform.localScale;
        new_scale.x *= size_mult.x;
        new_scale.y *= size_mult.y;
        transform.localScale = new_scale;
    }
}
