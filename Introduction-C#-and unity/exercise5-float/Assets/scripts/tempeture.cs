using UnityEngine;

public class tempeture : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        


        
    }

    double cel_to_fer(double cel)
    {
        return ((cel * 9) / 5) + 32;
    }

    double fer_to_cel(double fer)
    {
        return ((fer - 32) * 5 / 9);
    }

    double cel_to_fer_to_cel(double cel)
    {
        print("original Celsius: "+cel);
        double fer = cel_to_fer(cel);
        print("converted to fer: " + fer);
        print("back to cel: " + fer_to_cel(fer));
    }

    double cel_to_fer_to_cel(double fer)
    {
        print("original fer: " + fer);
        double cel = fer_to_cel(fer);
        print("converted to cel: " + cel);
        print("back to cel: " + cel_to_fer(fer));
    }

}

