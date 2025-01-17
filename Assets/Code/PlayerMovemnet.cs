using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovemnet : MonoBehaviour
{
    public PlayInputControl inputControl;
    public Vector2 inputDirection;
    private Rigidbody2D rb;
    [Header("基本参数")]
    public float speed;
    public float jumpForce;
    // Start is called before the first frame update
    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        inputControl = new PlayInputControl();
        inputControl.Player.JumP.started += Jump;
    }

    private void OnEnable()
    {
        inputControl.Enable();
    }

    private void OnDisable()
    {
        inputControl.Disable();
    }

    private void Update()
    {
        inputDirection = inputControl.Player.Move.ReadValue<Vector2>();
    }

    // Update is called once per frame
    private void Jump(InputAction.CallbackContext context)
    {
        Debug.Log("Jump");
        rb.AddForce(transform.up * jumpForce);
    }

    private void FixedUpdate()
    {
        Move();
    }

    public void Move()
    {
        rb.velocity = new Vector2(inputDirection.x * speed * Time.deltaTime, rb.velocity.y);

        int faceDir = (int)transform.localScale.x;

        if (inputDirection.x > 0)
            faceDir = 1;
        if (inputDirection.x < 0)
            faceDir = -1;

        transform.localScale = new Vector3(faceDir, 1, 1);
    }
}
