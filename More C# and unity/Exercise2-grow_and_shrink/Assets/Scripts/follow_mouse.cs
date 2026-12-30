using UnityEngine;
using UnityEngine.InputSystem;

public class follow_mouse : MonoBehaviour
{

    float coli_half_width;
    float coli_half_height;

    public bool follow_enabled = true;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        BoxCollider2D coli = GetComponent<BoxCollider2D>();
        coli_half_height = coli.size.y / 2.0f;
        coli_half_width = coli.size.x / 2.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (Mouse.current.leftButton.isPressed && follow_enabled)
        {
            follow_mouse_within_screen();
        }
        
        
    }

    float clampf(float value, float min, float max)
    {
        if (value < min)
        {
            value = min;
        }
        else if (value > max)
        {
            value = max;
        }
        return value;
    }

    public void follow_mouse_within_screen() 
    {
        Vector2 mouse_pos = Mouse.current.position.ReadValue();
        mouse_pos = Camera.main.ScreenToWorldPoint(mouse_pos);

        mouse_pos = in_screen_pos(mouse_pos);

        transform.position = mouse_pos;
    }


    Vector2 in_screen_pos(Vector2 pos)
    {
        pos.y = clampf(
            pos.y,
            screenUtils.ScreenBottom + coli_half_height,
            screenUtils.ScreenTop - coli_half_height
            );
        pos.x = clampf(
            pos.x,
            screenUtils.ScreenLeft + coli_half_width,
            screenUtils.ScreenRight - coli_half_width
            );
        return pos;
    }

}
