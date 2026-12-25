using UnityEngine;
using UnityEngine.InputSystem;

public class follow_mouse : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        Vector2 mouse_pos = Mouse.current.position.ReadValue();
        mouse_pos = Camera.main.ScreenToWorldPoint(mouse_pos);
        transform.position = mouse_pos;
        
    }
}
