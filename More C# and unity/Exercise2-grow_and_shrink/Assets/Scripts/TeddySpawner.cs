using Mono.Cecil;
using UnityEngine;
using System.Collections.Generic;

public class TeddySpawner : MonoBehaviour
{
    Timer timer;

    
    [SerializeField]
    float duration = 1;
    [SerializeField]
    GameObject teddy_prefab;

    float min_x_spawn;
    float min_y_spawn;
    float max_x_spawn;
    float max_y_spawn;
    [SerializeField] List<Sprite> sprites;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timer = gameObject.AddComponent<Timer>();
        //explode_timer = gameObject.AddComponent<Timer>();
        timer.duration = duration;
        timer.start();
        timer.finished += on_timer_finished;
        //explode_timer.duration = duration;
        float border_size = 0.16f;
        float height = Camera.main.orthographicSize * 2;
        float width = height * Camera.main.aspect - border_size;
        height -= border_size;
        min_x_spawn = -width / 2;
        max_x_spawn = width / 2;
        min_y_spawn = -height / 2;
        max_y_spawn = height / 2;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void on_timer_finished()
    {
        timer.start();
        spawn_teddy();
    }

    void spawn_teddy()
    {

        GameObject teddy = Instantiate(teddy_prefab) as GameObject;
        Vector3 pos = new Vector3
            (
            Random.Range(min_x_spawn,max_x_spawn),
            Random.Range(min_y_spawn,max_y_spawn)
            );
        teddy.transform.position = pos;
        int sprite_index = Random.Range(0, sprites.Count);
        SpriteRenderer teddy_renderer = teddy.GetComponent<SpriteRenderer>();
        teddy_renderer.sprite = sprites[sprite_index];
        teddy.tag = "Explosive";
    }
}
