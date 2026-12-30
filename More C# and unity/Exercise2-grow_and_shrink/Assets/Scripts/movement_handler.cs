using Unity.Mathematics;
using UnityEngine;

public class movement_handler : MonoBehaviour
{
    InputActions Input;

    float max_speed = 2.0f;
    float speed = 0.0f;
    Vector2 Direction = new Vector2(0,0);

    float coli_half_height;
    float coli_half_width;

    private void Awake()
    {
        Input = new InputActions();
        Input.Enable();

    }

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
        input_handler();
        move();
    }

    bool is_moving = false;
    void input_handler()
    {
        is_moving = false;
        Vector2 new_dir = new Vector2(0, 0);
        if (Input.teddy.left.IsPressed() && !Input.teddy.right.IsPressed())
        {
            is_moving = true;
            new_dir.x = -1;
        }
        else if(Input.teddy.right.IsPressed() && !Input.teddy.left.IsPressed())
        {
            is_moving = true;
            new_dir.x = 1;
        }

        if (Input.teddy.up.IsPressed() && !Input.teddy.down.IsPressed())
        {
            is_moving = true;
            new_dir.y = 1;
        }
        else if(Input.teddy.down.IsPressed() && !Input.teddy.up.IsPressed())
        {
            is_moving = true;
            new_dir.y = -1;
        }
        Vector2 norm = new_dir.normalized;
        Direction.x = lerpf(Direction.x, norm.x, Time.deltaTime/2);
        Direction.y = lerpf(Direction.y, norm.y, Time.deltaTime/2);
    }

    void move()
    {
        int sign = is_moving ? 1 : -2;
        speed = clampf(speed + 3 * sign * Time.deltaTime, 0,max_speed);

        Vector2 new_pos = transform.position;
        
        new_pos.x = lerpf(new_pos.x,new_pos.x + Direction.x * speed, 4*Time.deltaTime);
        new_pos.y = lerpf(new_pos.y, new_pos.y + Direction.y * speed, 4*Time.deltaTime);

        float angle = Mathf.Atan2(Direction.y, Direction.x) -Mathf.PI/2;

        float half_width = 
            Mathf.Abs(coli_half_width * Mathf.Cos(angle))
            + 
            Mathf.Abs(coli_half_height * Mathf.Sin(angle)
            );
        float half_height =
            Mathf.Abs(coli_half_width * Mathf.Sin(angle))
            +
            Mathf.Abs(coli_half_height * Mathf.Cos(angle)
            );

        new_pos = screenUtils.in_screen_pos(new_pos,half_height,half_width);
        transform.position = new_pos;
        if(Direction.sqrMagnitude > 0.0001f)
        {
            float curr = transform.rotation.eulerAngles.z;
            float new_angle = Mathf.LerpAngle(curr, angle * Mathf.Rad2Deg, 10*Time.deltaTime);
            transform.rotation = Quaternion.AngleAxis(new_angle, Vector3.forward);
        }


    }

    

    float lerpf(float x, float y, float offset)
    {
        float result = x * (1-offset) + y * (offset);
        return result;
    }

    float clampf(float x,float min,float max)
    {
        if (x < min)
        {
            x = min;
        }
        else if (x > max) 
        {
            x = max;
        }
        return x;
    }

}
