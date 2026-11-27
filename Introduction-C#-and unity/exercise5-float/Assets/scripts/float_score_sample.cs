using UnityEngine;

public class float_score_sample : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int score = 56;
        int maxScore = 100;
        float percent = ((float)score/maxScore) *100;
        print("percent: " + percent + "%");
    }

}
