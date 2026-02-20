using UnityEngine;

public class CircleLayout : MonoBehaviour
{
    public float radius = 5f; // El radio del círculo

    // Esta función se puede ejecutar desde el Inspector sin dar a Play
    [ContextMenu("Organize in Circle")] 
    public void Organize()
    {
        // Contamos cuántos hijos (PickUps) tiene este objeto
        int childCount = transform.childCount;

        for (int i = 0; i < childCount; i++)
        {
            // Calculamos el ángulo para cada objeto (en radianes)
            float angle = i * Mathf.PI * 2 / childCount;
            
            // Calculamos las posiciones X y Z usando Seno y Coseno
            float x = Mathf.Cos(angle) * radius;
            float z = Mathf.Sin(angle) * radius;

            // Obtenemos el hijo actual
            Transform child = transform.GetChild(i);
            
            // Aplicamos la nueva posición local respecto al padre
            child.localPosition = new Vector3(x, 0, z);
        }
    }
}