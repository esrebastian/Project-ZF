using UnityEngine;

namespace ProjectZF.Data
{
    [CreateAssetMenu(fileName = "NewCharacterData", menuName = "ProjectZF/Character Data")]
    public class CharacterData : ScriptableObject
    {
        [Header("Información General")]
        public string characterName;

        [Header("Estadísticas de Vida y Defensa")]
        public float maxHealth = 100f;
        public float baseDefense = 0f;
        public float maxGuardResistance = 50f; // Para el Guard Break

        [Header("Sistema de Energía")]
        public int maxEnergySegments = 5; // Tu diseño indica máximo 5 segmentos

        [Header("Físicas y Movimiento")]
        public float walkSpeed = 5f;
        public float dashSpeed = 12f;
        public float jumpForce = 10f;
        
        [Header("Tiempos y Ventanas")]
        public float counterWindowDuration = 0.3f; // Ventana para activar un Counter con éxito
        public float missChangeVulnerability = 0.5f; // Castigo de 0.5s si falla el ataque de entrada
    }
}