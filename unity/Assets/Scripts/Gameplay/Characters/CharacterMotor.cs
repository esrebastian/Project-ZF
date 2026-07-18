using UnityEngine;

namespace ProjectZF.Gameplay.Characters
{
    [RequireComponent(typeof(Rigidbody2D))] 
    public class CharacterMotor : MonoBehaviour
    {
        private Rigidbody2D rb;
        private float speed;
        private float jumpForce;
        private float horizontalInput;
        
        // Nuevas variables para el control vertical (Saltar y Agacharse)
        private float verticalInput;
        public bool IsCrouching { get; private set; } // Propiedad para que otros scripts sepan si está agachado

        public void Setup(float walkSpeedData, float dashSpeedData, float jumpForceData)
        {
            speed = walkSpeedData;
            jumpForce = jumpForceData;
        }

        void Start()
        {
            rb = GetComponent<Rigidbody2D>();
        }

        void Update()
        {
            // 1. Capturamos movimiento horizontal (A/D o Flechas)
            horizontalInput = Input.GetAxisRaw("Horizontal");

            // 2. Capturamos movimiento vertical (W/S o Flechas)
            // W o Flecha Arriba da 1 | S o Flecha Abajo da -1
            verticalInput = Input.GetAxisRaw("Vertical");

            // 3. CAMBIO DE SALTO: Si presiona W (o flecha arriba) y está tocando el suelo
            if (verticalInput > 0.1f && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
            {
                // Si estaba agachado, se levanta al saltar
                IsCrouching = false;
                Jump();
            }

            // 4. LÓGICA DE AGACHARSE: Si mantiene presionado S (o flecha abajo) y está en el suelo
            if (verticalInput < -0.1f && Mathf.Abs(rb.linearVelocity.y) < 0.01f)
            {
                IsCrouching = true;
            }
            else
            {
                IsCrouching = false;
            }
        }

        void FixedUpdate()
        {
            // 5. Si está agachado, no debería poder caminar (regla clásica de juegos de lucha)
            if (IsCrouching)
            {
                rb.linearVelocity = new Vector2(0f, rb.linearVelocity.y);
            }
            else
            {
                // Si no está agachado, se mueve normalmente
                rb.linearVelocity = new Vector2(horizontalInput * speed, rb.linearVelocity.y);
            }
        }

        private void Jump()
        {
            rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
        }
    }
}