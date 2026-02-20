using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraController : MonoBehaviour
{
    // Referencia al objeto del jugador (la bola)
    public GameObject player;

    // Distancia fija que habrá entre la cámara y la bola
    private Vector3 offset;

    void Start()
    {
        // Calculamos la distancia inicial restando la posición de la cámara menos la del jugador
        offset = transform.position - player.transform.position; 
    }

    // LateUpdate se ejecuta justo después de que la bola se haya movido
    void LateUpdate()
    {
        // Actualizamos la posición de la cámara sumando la posición de la bola + el hueco (offset)
        transform.position = player.transform.position + offset;  
    }
}