using UnityEngine;

public class Look : MonoBehaviour
{
    public Transform vcam;

    [Header("Movement")]
    public float speed = 2.0f;

    [Header("Look Down To Move")]
    public float startMoveAngle = 20.0f;
    public float stopMoveAngle = 8.0f;

    [Header("Jump")]
    public float jumpAngle = -25.0f;
    public float jumpResetAngle = -10.0f;
    public float jumpHeight = 1.5f;

    [Header("Gravity")]
    public float gravity = -20f;

    [Header("Footstep Sound")]
    public AudioSource footstepSource;

    public bool moveForward;

    private CharacterController cc;
    private float verticalVelocity;
    private bool jumpReady = true;

    void Start()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (vcam == null || cc == null)
            return;

        float pitch = vcam.localEulerAngles.x;

        if (pitch > 180f)
            pitch -= 360f;

        // Aşağı bakınca yürü
        if (!moveForward && pitch >= startMoveAngle)
        {
            moveForward = true;
        }
        else if (moveForward && pitch <= stopMoveAngle)
        {
            moveForward = false;
        }

        Vector3 horizontalMove = Vector3.zero;

        if (moveForward)
        {
            horizontalMove = vcam.forward;
            horizontalMove.y = 0f;
            horizontalMove.Normalize();
            horizontalMove *= speed;
        }

        // Yere basıyorsa yerçekimini sabitle
        if (cc.isGrounded && verticalVelocity < 0f)
        {
            verticalVelocity = -2f;
        }

        // Yukarı bakınca bir kere zıpla
        if (cc.isGrounded && jumpReady && pitch <= jumpAngle)
        {
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            jumpReady = false;
        }

        // Tekrar zıplayabilmek için başı normale getirmen gerekir
        if (pitch > jumpResetAngle)
        {
            jumpReady = true;
        }

        verticalVelocity += gravity * Time.deltaTime;

        Vector3 finalMove = horizontalMove;
        finalMove.y = verticalVelocity;

        cc.Move(finalMove * Time.deltaTime);

        if (footstepSource != null)
        {
            if (moveForward && cc.isGrounded)
            {
                if (!footstepSource.isPlaying)
                    footstepSource.Play();
            }
            else
            {
                if (footstepSource.isPlaying)
                    footstepSource.Stop();
            }
        }
    }
}