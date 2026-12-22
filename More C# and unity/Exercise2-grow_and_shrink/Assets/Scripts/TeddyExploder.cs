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
    GameObject current_teddy = null;
    void explode_teddy()
    {
        current_teddy = GameObject.FindWithTag("Explosive");
        if (current_teddy != null)
        {
            GameObject explosion_object = Instantiate(explosion_prefab,current_teddy.transform);
            //explosion_object.transform.position = current_teddy.transform.position;
            Explosion explosion = explosion_object.GetComponent<Explosion>();
            explosion.finished += on_explode;
            
        }
    }
    void on_explode()
    {
        if(current_teddy != null)
        {
            Destroy(current_teddy);
        }
        
    }
}
