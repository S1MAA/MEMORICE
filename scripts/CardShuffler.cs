using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardShuffler : MonoBehaviour
{
    public List<Transform> positions; // Lista de posiciones predefinidas
    public List<GameObject> cards;   // Lista de cartas a colocar

    private void Start()
    {
        ShuffleCards();
    }

    private void ShuffleCards()
    {
        if (positions.Count != cards.Count)
        {
            Debug.LogError("El número de posiciones y cartas no coincide.");
            return;
        }

        // Crear una lista temporal para las posiciones disponibles
        List<Transform> availablePositions = new List<Transform>(positions);

        // Recorremos cada carta
        foreach (GameObject card in cards)
        {
            // Elegir una posición aleatoria de las disponibles
            int randomIndex = Random.Range(0, availablePositions.Count);
            Transform chosenPosition = availablePositions[randomIndex];

            // Colocar la carta en esa posición
            card.transform.position = chosenPosition.position;

            // Remover la posición usada de la lista
            availablePositions.RemoveAt(randomIndex);
        }
    }
}
