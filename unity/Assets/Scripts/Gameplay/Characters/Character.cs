using UnityEngine;
using ProjectZF.Data;

namespace ProjectZF.Gameplay.Characters
{
    public class Character : MonoBehaviour
    {
        [Header("Character Data")]
        [SerializeField] private CharacterData characterData;

        public CharacterData Data => characterData;

        // Referencias a todos tus subcomponentes
        public CharacterHealth Health { get; private set; }
        public CharacterEnergy Energy { get; private set; }
        public CharacterCombat Combat { get; private set; }
        public CharacterMotor Motor { get; private set; }
        public CharacterDefense Defense { get; private set; }
        public CharacterSkills Skills { get; private set; }
        public CharacterSupport Support { get; private set; }

        private void Awake()
        {
            // Inicializamos todas las referencias de tus componentes
            Health = GetComponent<CharacterHealth>();
            Energy = GetComponent<CharacterEnergy>();
            Combat = GetComponent<CharacterCombat>();
            Motor = GetComponent<CharacterMotor>();
            Defense = GetComponent<CharacterDefense>();
            Skills = GetComponent<CharacterSkills>();
            Support = GetComponent<CharacterSupport>();

            // Control de seguridad
            if (characterData == null)
            {
                Debug.LogError($"¡Falta el CharacterData en el objeto {gameObject.name}! Asigna un ScriptableObject.");
                return;
            }

            // Repartimos los datos a cada componente al arrancar
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            if (Health != null) Health.Setup(characterData.maxHealth, characterData.baseDefense);
            if (Energy != null) Energy.Setup(characterData.maxEnergySegments);
            if (Motor != null) Motor.Setup(characterData.walkSpeed, characterData.dashSpeed, characterData.jumpForce);
            if (Defense != null) Defense.Setup(characterData.maxGuardResistance);
        }
    }
}