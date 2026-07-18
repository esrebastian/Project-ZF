using UnityEngine;

namespace ProjectZF.Gameplay.Characters
{
    public class CharacterHealth : MonoBehaviour
    {
        private float maxHealth;
        private float currentHealth;
        private float defense;

        public void Setup(float maxHealthData, float defenseData)
        {
            maxHealth = maxHealthData;
            defense = defenseData;
            currentHealth = maxHealth;
            
            Debug.Log($"Componente de Vida Inicializado: {currentHealth}/{maxHealth} HP.");
        }
    }
}