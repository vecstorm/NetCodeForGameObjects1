using System;
using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float speed = 5f;

    private float originalSpeed;
    private Coroutine speedBoostCoroutine;
    private Coroutine jumpBoostCoroutine;

    [Header("Jump")]
    [SerializeField] private float jumpForce = 3f;
    private float originalJump;

    [Header("Ground Check")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private float groundDistance = 0.3f;
    [SerializeField] private LayerMask groundLayer;

    [Header("Rotation")]
    [SerializeField] private float rotationSpeed = 360f;

    [SerializeField] private Transform weaponAimPivot;

    private float cameraPitch;

    private Vector2 inputVector;
    private Rigidbody rb;
    private bool isGrounded;
    private bool simulationEnabled;

    private bool movementLocked = false;

    private float cameraYaw;


    private void Awake()
    {
        //obtenemos la referncia del RB del GameObject
        rb = GetComponent<Rigidbody>();

        originalSpeed = speed; //Seteamos la variable a la velocidad actual

        originalJump = jumpForce;
    }

    //REcibe llos datos de los inputs pero no lee el teclado
    //Nos indica la dirección de movimiento
    public void SetInput(Vector2 input, float yaw, float pitch)
    {
        //Hacemos que las diagonales no sean mas rapidas y limitamos la magnitud de entrada a 1
        inputVector = Vector2.ClampMagnitude(input, 1f); 
        cameraYaw = yaw; // movimiento en dirección a la que mira la camara
        cameraPitch = pitch; //para inclinar el arma arriba y abajo

    }

    //Permite activarr o desactivas las fisicas
    // la red decidira cuando se tiene que activar
    public void SetSimulationEnabled(bool enabled)
    {
        simulationEnabled = enabled;
    }

    //Solicitamos un salto
    public void TryJump()
    {
        Debug.Log(
    $"TryJump: simulationEnabled={simulationEnabled}, " +
    $"isGrounded={isGrounded}"
);

        // No saltamos si la fisica esta desactivada o si el jugador no esta en el suelo
        if (!simulationEnabled || !isGrounded) return;

        //aplicamos un impulso instantaneo hacia arriba
        rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    public void SetMovementLocked(bool locked)
    {
        movementLocked = locked;

        if (locked) 
        {
            inputVector = Vector2.zero;
        }
    }

    private void FixedUpdate()
    {
        if (!simulationEnabled) return;
        if (movementLocked) return;

        isGrounded = Physics.Raycast(groundCheck.position, Vector3.down, groundDistance, groundLayer);

        //1.  creamos una rotación utilizando el ángulo horizontal de la cámara (movimiento relativo a la camara
        Quaternion cameraRotation = Quaternion.Euler(0f, cameraYaw, 0f);

        // 2. Obtenemos las direcciones relativas a la cámara
        Vector3 cameraForward = cameraRotation * Vector3.forward;
        Vector3 cameraRight = cameraRotation * Vector3.right;

        // 3. Combinamos ambas direcciones con el input
        Vector3 moveDirection = cameraForward * inputVector.y + cameraRight * inputVector.x;

        // 5. Ajustamos parta que el movimiento diagonal no sea mas rápido que el movimiento en línia recta
        moveDirection = Vector3.ClampMagnitude(moveDirection, 1f);

        Vector3 targetVelocity = moveDirection * speed;

        rb.linearVelocity = new Vector3( targetVelocity.x, rb.linearVelocity.y, targetVelocity.z);

        // hacia donde apunta la camara
        Quaternion targetRotation = Quaternion.Euler(0f, cameraYaw, 0f);

        // El RotateTowards Calcula una rotacion intermedia entre la actual y la deseada
        // multiplicamos la rotationSpeed por el fixedDeltaTime para un girar a velocidad constante
        Quaternion newRotation = Quaternion.RotateTowards(rb.rotation, targetRotation, rotationSpeed * Time.fixedDeltaTime);

        rb.MoveRotation(newRotation);

        weaponAimPivot.localRotation = Quaternion.Euler(cameraPitch, 0f, 0f);
    }


    //POWER UP VELOCITY
    public void ApplySpeedBoost(float multiplier, float duration)
    {

        if (!simulationEnabled)
        {
            return;
        }

        if (speedBoostCoroutine != null)
        {
            StopCoroutine(speedBoostCoroutine);
        }

        speedBoostCoroutine = StartCoroutine(SpeedBoostCoroutine(multiplier, duration));
    }

    private IEnumerator SpeedBoostCoroutine(float multiplier, float duration) //Controla cuanto dura el potenciador
    {
        speed = originalSpeed * multiplier; //seteamos la variable de velocidad multiplciando la original por el multiplicador

        yield return new WaitForSeconds(duration); //Espera los segundos que dura el power up

        speed = originalSpeed; //seteamos la velocidad otra vez a la original

        speedBoostCoroutine = null; //limpia la corrutina
    }

    // POWER UP JUMP

    public void ApplyJumpBoost(float multiplier, float duration)
    {
        if (!simulationEnabled)
            return;

        if (jumpBoostCoroutine != null)
        {
            StopCoroutine(jumpBoostCoroutine);
        }

        jumpBoostCoroutine = StartCoroutine(JumpBoostCoroutine(multiplier, duration));
    }

    private IEnumerator JumpBoostCoroutine(float multiplier, float duration)
    {
        jumpForce = originalJump * multiplier;

        yield return new WaitForSeconds(duration);

        jumpForce = originalJump;

        jumpBoostCoroutine = null;
    }
}

