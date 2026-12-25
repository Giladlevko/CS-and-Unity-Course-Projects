using UnityEngine;

public class TeddyExploder : MonoBehaviour
{
    Timer explode_timer;
    [SerializeField]
    float explode_dur = 1;
    [SerializeField]GameObject explosion_prefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        explode_timer = gameObject.AddComponent<Timer>();
        explode_timer.duration = explode_dur;
        explode_timer.start();
        explode_timer.finished += on_timer_end;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void on_timer_end()
    {
        explode_teddy();
        explode_timer.start();
    }
    void explode_teddy()
    {
        GameObject teddy = GameObject.FindWithTag("Explosive");
        if (teddy != null)
        {
            teddy.tag = "Untagged";
            
            GameObject explosion_object = Instantiate(explosion_prefab);
            explosion_object.transform.position = teddy.transform.position;
            Destroy(teddy);
        }
    }
}
