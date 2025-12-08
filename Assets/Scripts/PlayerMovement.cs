using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float moveSpeed = 5f;  // скорость игрока
    private Rigidbody2D rb;       // ссылка на Rigidbody
    private Vector2 movement;     // направление движения

    PlayerControls controls;


    private void Awake()
    {
        controls = new PlayerControls();
    }
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        controls.Enable();
    }

    private void OnDisable()
    {
        controls.Disable();
    }
    void Update()
    {
        movement = controls.Player.Move.ReadValue<Vector2>();
    }

    private void FixedUpdate() //вызывается с постоянным интревалом и работает с физикой
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }
}
