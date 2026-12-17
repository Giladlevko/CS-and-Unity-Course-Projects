using UnityEngine;

public class jumper : MonoBehaviour
{

    float min_x;
    float min_y;
    float max_x;
    float max_y;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        float edge_size = 0.16f;
        float half_height = Camera.main.orthographicSize - edge_size;
        float half_width = half_height * Camera.main.aspect - edge_size;
        min_x = -half_width;
        max_x = half_width;
        min_y = -half_height;
        max_y = half_height;
    }

    float total_deley_sec = 0.5f;
    float elapsed_time = 0.0f;

    // Update is called once per frame
    void Update()
    {
        //Every total_delay_sec the object moves to a different position on the screen
        elapsed_time += Time.deltaTime;
        if(elapsed_time >= total_deley_sec)
        {
            elapsed_time = 0.0f;
            transform.position = new Vector2(Random.Range(min_x, max_x), Random.Range(min_y, max_y));
            print(transform.position);
        }
        else
        {
            //print("nooooooooooooo");
            
        }

    }
}
