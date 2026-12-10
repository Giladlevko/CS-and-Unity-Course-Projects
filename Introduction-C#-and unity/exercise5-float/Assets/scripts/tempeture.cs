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
        double converted = fer_to_cel(fer);
        print("back to cel: " + converted);
        return converted;

    }

    double fer_to_cel_to_fer(double fer)
    {
        print("original fer: " + fer);
        double cel = fer_to_cel(fer);
        print("converted to cel: " + cel);
        double converted = cel_to_fer(fer);
        print("back to fer: " + converted);
        return converted;
    }

}

