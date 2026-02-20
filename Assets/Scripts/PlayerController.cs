using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    // 1. Referencias a componentes y objetos
    private Rigidbody rb;
    public TextMeshProUGUI countText;
    public GameObject winTextObject;

    // 2. Variables de configuración y datos
    public float speed = 10; // Solo una vez
    private int count;
    private float movementX; // Solo una vez
    private float movementY; // Solo una vez

    // Start se llama al inicio
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        count = 0;
        SetCountText();
        winTextObject.SetActive(false);
    }

    // Se llama al mover el joystick o teclas
    void OnMove(InputValue movementValue)
    {
        Vector2 movementVector = movementValue.Get<Vector2>();
        movementX = movementVector.x;
        movementY = movementVector.y;
    }

    // Cálculos de física
    private void FixedUpdate()
    {
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        rb.AddForce(movement * speed);
    }

    // Al chocar con coleccionables
    void OnTriggerEnter(Collider other) 
    {
        if (other.gameObject.CompareTag("PickUp")) 
        {
            other.gameObject.SetActive(false);
            count = count + 1;
            SetCountText();
        }
    }

    // Actualizar la interfaz
    void SetCountText()
    {
        countText.text = "Count: " + count.ToString();

        // IMPORTANTE: Cambia el 12 por el número de cubitos que tengas en tu escena
        if (count >= 12) 
        {
            winTextObject.SetActive(true);
        }
    }
}