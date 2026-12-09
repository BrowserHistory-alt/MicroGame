using UnityEngine;
using Unity.FPS.Gameplay;

[RequireComponent(typeof(PlayerCharacterController), typeof(PlayerInputHandler))]
public class PlayerDoubleJump : MonoBehaviour
{

    public int MaxAirJumps = 1;
    public float DoubleJumpForce = 0f;
    private PlayerCharacterController m_Controller;
    private PlayerInputHandler m_InputHandler;
    private int m_AirJumpsRemaining;

    void Start()
    {
        m_Controller = GetComponent<PlayerCharacterController>();
        m_InputHandler = GetComponent<PlayerInputHandler>();
        

        if (DoubleJumpForce <= 0f)
        {
            DoubleJumpForce = m_Controller.JumpForce;
        }
    }

    void Update()
    {

        if (m_Controller.IsGrounded)
        {
            m_AirJumpsRemaining = MaxAirJumps;
            return;
        }

        
        if (!m_Controller.HasJumpedThisFrame && m_AirJumpsRemaining > 0 && m_InputHandler.GetJumpInputDown())
        {
            PerformAirJump();
        }
    }

    private void PerformAirJump()
    {
        m_AirJumpsRemaining--;

        
        Vector3 velocity = m_Controller.CharacterVelocity;
        velocity.y = 0f;
        velocity += Vector3.up * DoubleJumpForce;
        m_Controller.CharacterVelocity = velocity;

        
    }
}