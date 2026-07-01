using UnityEngine;
//using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] public Rigidbody2D rb;
    [SerializeField] private float minsSound = 0.8f;
    [SerializeField] private float maxSound = 1.2f;
    private Animator animator;
    private Vector2 direction;

    private float speed = 10.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        direction.x = Input.GetAxisRaw("Horizontal");
        direction.y = Input.GetAxisRaw("Vertical");

        if (Global.Instance != null && Global.Instance.isTransitioning)
        {
            direction = Vector2.zero;
            rb.linearVelocity = Vector2.zero;
            animator.SetBool("IsMoving", false);
            FootstepAudioHandler();
            return;
        }

        if (direction.x != 0f || direction.y != 0f)
        {
            direction.Normalize();
            rb.linearVelocity = direction * speed;

            animator.SetFloat("MoveX", direction.x);
            animator.SetFloat("MoveY", direction.y);

            animator.SetBool("IsMoving", true);
            FootstepAudioHandler();
        }
        else
        {
            rb.linearVelocity = Vector2.zero;

            animator.SetBool("IsMoving", false);
            FootstepAudioHandler();
        }
        
    }
    
    private void FootstepAudioHandler()
    {
        if(direction.sqrMagnitude > 0)
        {
            if (!footstepAudio.isPlaying)
            {
                footstepAudio.pitch = Random.Range(minsSound, maxSound);
                footstepAudio.Play();
            }
        }
        else
        {
            if (footstepAudio.isPlaying)
            {
                footstepAudio.Stop();
            }
        }
    }


}
