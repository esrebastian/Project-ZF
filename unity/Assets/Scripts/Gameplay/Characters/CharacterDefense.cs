using UnityEngine;

namespace ProjectZF.Gameplay.Characters
{
    public class CharacterDefense : MonoBehaviour
    {
        private float maxGuardResistance;
        private float currentGuardResistance;

        // Esta función repara el error de conexión con el script principal
        public void Setup(float maxGuardData)
        {
            maxGuardResistance = maxGuardData;
            currentGuardResistance = maxGuardResistance; // Guardia al 100%
            
            Debug.Log($"Componente de Defensa Inicializado: {maxGuardResistance} de resistencia de guardia.");
        }
    }
}