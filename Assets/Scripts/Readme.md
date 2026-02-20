# Examen Unity Roll-a-Ball

## 2.a. Debug - Detección de contactos:
- He creado un nuevo Script llamado `DetectorColision` que detecta colisiones y avisa mediante ´OnCollisionEnter´, tambien se puede trabajar mediante Triggers.
![DetectorColision.png](img/DetectorColision.png)
- 
## 2.b. Persecucion del Cubo a la Bola:
- He creado un nuevo Script llamado `Persecución` que mediante el ´NavMeshAgent´ persigue a la bola.
![Persecucion.png](img/Persecucion.png)

- He creado otro Script ´Distancia´ (para separar responsabilidades), este Script mide la distancia entre el cubo y la bola, dependiendo de la distancia:
  - Si la bola esta a una distancia menor a 3, el cubo persigue a la bola.
  - Si la bola esta a una distancia mayor a 3, el cubo se detiene.
![Distancia.png](img/Distancia.png)


