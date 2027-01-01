using System.Collections;
using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public static Action onDisableMovement, onEnableMovement;
    private bool canMove = true;
    [SerializeField] LayerMask LM_Walkable;
    [SerializeField] ArmPivot armPivot;
    [SerializeField] Transform stickTransform, stickRestWP, stickMoveWP;
    [SerializeField] float groundCollisionCheckDist;
    InputAction moveAction;
    InputAction jumpAction;
    InputAction mouseMoveAction;

    public float MOVE_SPEED = 1.0f;
    public float JUMP_FORCE = 1.0f;

    public float DEFAULT_GRAV = 1.0f; //decreased gravity for higher jumping
    public float FALL_GRAV = 1.2f; //increased gravity for faster/snappier falling

    public float MIDAIR_WALK_DAMP; //Decreases horizontal movement while jumping/falling to eliminate that floaty feeling.
                                     //Walk speed is multplied by this float
    
    public Rigidbody2D m_Rigidbody;

    bool canJump = true;

    public enum PLAYER_STATE
    {
        IDLE,
        WALKING,
        JUMPING,
        FALLING
    }
    private PLAYER_STATE  state;


    public PLAYER_STATE GetState() { return state; }

    public void SetJump(bool jump)
    {
        canJump = jump;
    }

    public bool GetJump() { return canJump; }

    [SerializeField] float timeBetweenStepSounds = 1f;
    [SerializeField] AudioClip footstepSound;
    private AudioSource audioSource;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.visible = false;
        GameManager.Instance.player = this;
        state = PLAYER_STATE.IDLE;
        m_Rigidbody = GetComponent<Rigidbody2D>();
        moveAction = InputSystem.actions.FindAction("Move");
        jumpAction = InputSystem.actions.FindAction("Jump");
        //mouseMoveAction = InputSystem.actions.FindAction("MouseMove");
        m_Rigidbody.gravityScale = DEFAULT_GRAV;
        transform.position = Settings.checkpointPos;

        audioSource = GetComponent<AudioSource>();
        StartCoroutine(playWalkingSoundsRoutine());
    }
    private void OnEnable()
    {
        onEnableMovement += HandleEnableMovement;
        onDisableMovement += HandleDisableMovement;
    }
    private void OnDisable()
    {
        onEnableMovement -= HandleEnableMovement;
        onDisableMovement -= HandleDisableMovement;
    }

    void ChangeState(PLAYER_STATE newState)
    {
        Debug.Log(newState);
        if(newState == PLAYER_STATE.FALLING)
        {
            m_Rigidbody.gravityScale = FALL_GRAV;
        }
        else if(newState == PLAYER_STATE.IDLE)
        { 
            if(state == PLAYER_STATE.FALLING)
            {
                m_Rigidbody.gravityScale = DEFAULT_GRAV;
            }
        }
        state = newState;
    }

    void Update()
    {
        if (!canMove) return;

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ExtendStick();
        }
        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            RetractStick();
        }
        if (!CheckForGround())
        {
            Debug.Log("No ground underneath");
            state = PLAYER_STATE.JUMPING;
        }
        Vector2 moveInput = Vector2.zero;
        if (moveAction != null)
        {
            moveInput = moveAction.ReadValue<Vector2>();
            UpdateFacingDirection(moveInput);
        }

        //LOGIC WHILE GROUNDED
        if (state == PLAYER_STATE.IDLE || state == PLAYER_STATE.WALKING) //both walking and being idle should lead into walk and jumping so I'm lumping this here
        {
            //Movement logic (walking/jumping)
            if (moveAction != null)
            {
                
                if(moveInput == Vector2.zero && state != PLAYER_STATE.IDLE) //not jumping or walking, but not in idle state
                {
                    ChangeState(PLAYER_STATE.IDLE);
                }
                else if(moveInput != Vector2.zero && state  != PLAYER_STATE.WALKING)
                {
                    ChangeState(PLAYER_STATE.WALKING);
                }
                
            }

            if (jumpAction != null && jumpAction.triggered && canJump)
            {
                m_Rigidbody.AddForce(Vector2.up * JUMP_FORCE);
                SetJump(false);
                ChangeState(PLAYER_STATE.JUMPING);
            }
        }

        //Logic for jumping and falling
        else if(state == PLAYER_STATE.JUMPING)
        {
            moveInput *= MIDAIR_WALK_DAMP;//changes movement speed when midair
            if (m_Rigidbody.linearVelocityY < 0.0f)
            {
                ChangeState(PLAYER_STATE.FALLING);
            }
        }

        else if(state == PLAYER_STATE.FALLING)
        {
            moveInput *= MIDAIR_WALK_DAMP; 
            if(CheckForGround())
            {
                SetJump(true);
                ChangeState(PLAYER_STATE.IDLE);
            }
        }

        if(moveInput != Vector2.zero)
        {
            gameObject.transform.Translate(moveInput.x * Time.deltaTime * MOVE_SPEED, 0, 0);
        }

    }
    private void UpdateFacingDirection(Vector2 moveInput)
    {
        if(moveInput.x == 0) return;
        if(moveInput.x > 0) //right move
        {
            transform.localScale = Vector3.one;
            armPivot.isFlipped = false;
        } else
        {
            transform.localScale = new Vector3(-1, 1, 1);
            armPivot.isFlipped = true;
        }
    }
    private bool CheckForGround()
    {
        Debug.DrawLine(transform.position, (transform.position + Vector3.down * groundCollisionCheckDist));
        return Physics2D.BoxCast(transform.position, Vector2.one, 0, Vector2.down, groundCollisionCheckDist, LM_Walkable);
    }
    private IEnumerator playWalkingSoundsRoutine()
    {
        while(true)
        {
            if (state == PLAYER_STATE.WALKING) audioSource.PlayOneShot(footstepSound, audioSource.volume * Settings.SFX_VOLUME);

            yield return new WaitForSeconds(timeBetweenStepSounds);
        }
    }
    private void HandleDisableMovement()
    {
        canMove = false;
        RetractStick();
    }
    private void HandleEnableMovement()
    {
        canMove = true;
    }
    private void ExtendStick()
    {
        stickTransform.rotation = stickMoveWP.rotation;
        stickTransform.position = stickMoveWP.position;
    }
    private void RetractStick()
    {
        stickTransform.rotation = stickRestWP.rotation;
        stickTransform.position = stickRestWP.position;
    }
}
