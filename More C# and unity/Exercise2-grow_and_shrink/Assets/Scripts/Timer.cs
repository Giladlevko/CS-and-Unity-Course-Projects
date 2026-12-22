using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Timeline;

public class Timer : MonoBehaviour
{
    float elapsed_time = 0;

    enum States { Running,Idle};
    States state = States.Idle;
    public event System.Action finished;

    /// <summary>
    /// The Duration of the timer. Can only be changed when the timer is Idle.
    /// </summary>

    private float _duration;
    public float duration
    {
        set
        {
            if(state == States.Idle)
            {
                _duration = value;
            }
        }

        get
        {
            return _duration;
        }
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        duration = 1.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if(state == States.Running)
        {
            elapsed_time += Time.deltaTime;
            if(elapsed_time >= duration)
            {
                finish();
            }
        }
    }
    /// <summary>
    /// Start the timer. If a positive argument is provided,
    /// it will be used for the duration of the timer.
    /// Otherwise the duration will be the previously changed duration, or the default which is 1
    /// </summary>
    /// <param name="dur"></param>
    public void start(float dur = -1)
    {
        if(dur > 0) { duration =  dur; }
        state = States.Running;
        elapsed_time = 0;
        print("Timer started!");
    }
    /// <summary>
    /// Stops the timer.
    /// </summary>
    public void stop()
    {
        finish();
    }
    void finish()
    {
        elapsed_time = 0;
        state = States.Idle;
        finished?.Invoke();
        print("Timer finished!");
    }
}
