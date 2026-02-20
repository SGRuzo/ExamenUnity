using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotator : MonoBehaviour
{
    // Update se llama en cada frame
    void Update()
    {
        // Rotamos el objeto en los tres ejes. 
        // Multiplicamos por Time.deltaTime para que la rotación sea fluida y no dependa de la potencia del PC.
        transform.Rotate(new Vector3(15, 30, 45) * Time.deltaTime);
    }
}