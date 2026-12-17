using UnityEngine;

public class scaler : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }
    float sec_scale_factor = 4.0f;
    float dur = 1.0f;
    float elapsed_time;
    int sign = 1;
    // Update is called once per frame
    void Update()
    {
        
        elapsed_time += Time.deltaTime;
        if(elapsed_time >= dur)
        {
            elapsed_time = 0;
            sign *= -1;
        }
        float scale_change = sec_scale_factor * Time.deltaTime * sign; 

        float xs = transform.localScale.x + scale_change;
        float ys = transform.localScale.y + scale_change;
        transform.localScale = new Vector2(xs,ys);
        print(transform.localScale);

    }
}
