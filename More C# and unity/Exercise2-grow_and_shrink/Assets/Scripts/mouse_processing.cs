using UnityEngine;
using UnityEngine.InputSystem;

public class mouse_processing : MonoBehaviour
{

    [SerializeField]GameObject teddy_prefab;
    [SerializeField] GameObject explosion_prefab;

    private InputActions Input;

    private void Awake()
    {
        Input = new InputActions();
        Input.Enable();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.teddy.spawn.WasPressedThisFrame())
        {
            print("Spawn teddy");
            GameObject teddy = Instantiate(teddy_prefab);
            Vector2 mouse_pos = Mouse.current.position.ReadValue();
            teddy.GetComponent<follow_mouse>().follow_mouse_within_screen();
            teddy.GetComponent<follow_mouse>().follow_enabled = false;

        }

        else if (Input.teddy.explode.WasPressedThisFrame()) 
        {
            GameObject teddy = GameObject.FindWithTag("Teddy");
            if (teddy)
            {
                print("Explode teddy");
                GameObject explosion = Instantiate(explosion_prefab);
                explosion.transform.position = teddy.transform.position;
                Destroy(teddy);
            }
        }
    }
}
