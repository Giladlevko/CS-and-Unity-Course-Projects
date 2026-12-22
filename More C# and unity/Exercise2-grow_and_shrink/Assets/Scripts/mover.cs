using UnityEngine;

public class mover : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // get the game object moving
        float max_mag = 5.0f;
        float min_mag = 3.0f;
        float angle = Random.Range(0, 2 * Mathf.PI);
        Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
        float mag = Random.Range(min_mag, max_mag);
        Rigidbody2D rigid_body = GetComponent<Rigidbody2D>();
        rigid_body.AddForce(dir*mag, ForceMode2D.Impulse);

    }

    /// <summary>
    /// Called on collision
    /// </summary>
    /// <param name="collision"></param>
    private void OnCollisionEnter2D(Collision2D collision)
    {
        print("Ouch!");
    }

}
