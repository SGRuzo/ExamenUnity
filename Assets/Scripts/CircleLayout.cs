using UnityEngine;

public class CircleLayout : MonoBehaviour
{
    public float radius = 5f; // El radio del círculo
    
    public void Organize()
    {
        // Contamos cuántos PickUps tiene en la escena
        int childCount = transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            // Calculamos el ángulo para cada objeto
            float angle = i * Mathf.PI * 2 / childCount;
            
            // Calculamos las posiciones X y Z usando Seno y Coseno
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            // Obtenemos el PickUp actual
            Transform child = transform.GetChild(i);
            
            // Aplicamos la nueva posición local respecto al PickUpParent
            child.localPosition = new Vector3(x, 0, z);
        }
    }
}