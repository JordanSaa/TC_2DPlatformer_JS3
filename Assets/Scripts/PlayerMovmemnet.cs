using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
public float m_Speed = 10.0f;
public float m_JumpPower = 10f;


public float m_DashSpeed = 20f;
public float m_DashTime = 0.6f;
public float m_DashCooldown = 2.5f;
private bool m_CanDash = true;    

Rigidbody2D m_Rigidbody;
Animator m_Animator;

public bool m_IsGrounded = true;

// Stone sounds (default ground)
public AudioClip[] m_StoneSteps;       // Stone Run 1-5
public AudioClip m_StoneJump;
public AudioClip m_StoneLand;

// Wood sounds (ground with WoodFloor.cs)
public AudioClip[] m_WoodSteps;        // Wood Run 1-5
public AudioClip m_WoodJump;
public AudioClip m_WoodLand;

public float m_StepTime = 0.3f;        // time between footsteps
private float m_StepTimer;
private bool m_WasGrounded = true;       // used to check for landing
private bool m_OnWood = false;           // true when standing on wood
AudioSource m_Audio;

private bool m_IsDashing = false;
public bool IsDashing => m_IsDashing;   // PlayerHealth ignores hits while this is true

    void Start()
    {
        m_Rigidbody = GetComponent<Rigidbody2D>();
        m_Animator = GetComponent<Animator>();
        m_Audio = GetComponent<AudioSource>();
    }

    void Update()
    {
        if (m_IsDashing)
            return;

        float xMove = Input.GetAxisRaw("Horizontal");

        m_Rigidbody.linearVelocity =
            new Vector2(xMove * m_Speed, m_Rigidbody.linearVelocity.y);

        m_Animator.SetFloat("Speed", Mathf.Abs(xMove));
        m_Animator.SetFloat("VerticalVelocity", m_Rigidbody.linearVelocity.y);
        m_Animator.SetBool("IsGrounded", m_IsGrounded);

        // Jump
        if (Input.GetKeyDown(KeyCode.Space) && m_IsGrounded)
        {
            m_Rigidbody.linearVelocity =
                new Vector2(m_Rigidbody.linearVelocity.x, m_JumpPower);

            m_IsGrounded = false;

            if (m_OnWood)
                PlaySound(m_WoodJump);
            else
                PlaySound(m_StoneJump);
        }

        // Footsteps while running on the ground
        m_StepTimer -= Time.deltaTime;
        if (m_IsGrounded && xMove != 0 && m_StepTimer <= 0)
        {
            if (m_OnWood)
                PlayRandomSound(m_WoodSteps);
            else
                PlayRandomSound(m_StoneSteps);

            m_StepTimer = m_StepTime;
        }

        // Land sound when touching the ground again
        if (m_IsGrounded && !m_WasGrounded)
        {
            if (m_OnWood)
                PlaySound(m_WoodLand);
            else
                PlaySound(m_StoneLand);
        }
        m_WasGrounded = m_IsGrounded;

        // Dash
        if (Input.GetKeyDown(KeyCode.LeftShift) && m_CanDash)
        {
            StartCoroutine(Dash());
        }

        // Flip character
        if (xMove > 0)
        {
            transform.localScale = new Vector3(3, 3, 1);
        }

        if (xMove < 0)
        {
            transform.localScale = new Vector3(-3, 3, 1);
        }
    }

    IEnumerator Dash()
    {
        m_CanDash = false;
        m_IsDashing = true;

        m_Animator.SetTrigger("Dash");

        float direction = Mathf.Sign(transform.localScale.x);

        m_Rigidbody.linearVelocity =
            new Vector2(direction * m_DashSpeed, 0f);

        yield return new WaitForSeconds(m_DashTime);

        m_IsDashing = false;

        yield return new WaitForSeconds(m_DashCooldown);

        m_CanDash = true;
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            m_IsGrounded = true;

            // Check what the ground is made of
            m_OnWood = collision.gameObject.GetComponent<WoodFloor>() != null;
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        if (IsGround(collision.gameObject))
        {
            m_IsGrounded = false;
        }
    }

    // Ground-tagged objects and moving platforms both count as ground
    bool IsGround(GameObject obj)
    {
        return obj.CompareTag("Ground") || obj.GetComponent<MovingPlatform>() != null;
    }

    // Skips the sound if it hasn't been set in the Inspector
    void PlaySound(AudioClip clip)
    {
        if (m_Audio != null && clip != null)
            m_Audio.PlayOneShot(clip);
    }

    void PlayRandomSound(AudioClip[] clips)
    {
        if (clips != null && clips.Length > 0)
            PlaySound(clips[Random.Range(0, clips.Length)]);
    }
}