using System;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private float jumpHeight = 1.2f;
    [SerializeField] private float gravity = -25f;
    [SerializeField] private float acc = 60f;
    [SerializeField] private float dec = 80f;
    
    private Vector3 horizontalVelocity;
    private float verticalVelocity;
    
    private CharacterController cc;
    private void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    private void Update()
    {
        HandleHorizontal();
        HandleVertical();

        var velocity = horizontalVelocity + Vector3.up * verticalVelocity;
        cc.Move(velocity * Time.deltaTime);
    }

    private void HandleHorizontal()
    {
        var input =  new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        input =  Vector2.ClampMagnitude(input, 1f);
        
        var worldSpaceDir = transform.right * input.x + transform.forward * input.y;
        var targetVelocity = worldSpaceDir * moveSpeed;
        
        var hasInput = input.sqrMagnitude > 0.01f;
        var rate = hasInput ? acc : dec;
        horizontalVelocity = Vector3.MoveTowards(horizontalVelocity, targetVelocity, rate * Time.deltaTime);
    }

    private void HandleVertical()
    {
        if (cc.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        if (cc.isGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity = (float)Math.Sqrt(jumpHeight * -2f * gravity);
        
        verticalVelocity += gravity * Time.deltaTime;
    }
}
