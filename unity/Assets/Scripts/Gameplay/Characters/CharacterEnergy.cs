using UnityEngine;

namespace ProjectZF.Gameplay.Characters
{
    public class CharacterEnergy : MonoBehaviour
    {
        private int maxEnergySegments;
        private float currentEnergy;

        // Esta función repara el error de conexión con el script principal
        public void Setup(int maxEnergySegmentsData)
        {
            maxEnergySegments = maxEnergySegmentsData;
            currentEnergy = 0f; // Empezamos la pelea con 0 de energía
            
            Debug.Log($"Componente de Energía Inicializado: Máximo {maxEnergySegments} segmentos.");
        }
    }
}