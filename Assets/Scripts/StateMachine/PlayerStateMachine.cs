using System;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerStateMachine : StateManager<PlayerStateMachine.EPlayerState>
{
    public enum EPlayerState{
        Idle,           // 0
        Walk,           // 1
        Duck,           // 2 real 3 
        Jump,           // 3 real 2
        Attacking,      // 4
        Blocking,       // 5 real 4? and form to 1 or 0 deppening on Bit_DOWN
        Hit,            // 6
        Knocked,        // 7 real has none set 
        Dashing,        // 8
        BackDashing,    // 9
        AirDashing,     // 10
        AirBackDashing  // 11
    }

    public enum Buttons
    {
        light_attack,
        medium_attack,
        heavy_attack,
        special_attack
    }
    //public enum MovementButtons
    //{
    //    Forward,
    //    Forward_Down,
    //    Down,
    //    Backward_Down,
    //    Backward,
    //    Backward_Up,
    //    Up,
    //    Forward_Up
    //}

    // [SerializeField] private CustomRigidbody2D customRb;
    [SerializeField] private float width;
    [SerializeField] private float height;
    public float moveSpeed = 5.0f;
    public float jumpForce = 10.0f;
    public float lowJumpMultiplier = 2.0f;
    public float fallMultiplier = 3.0f;
    public float angledJump = 3.0f;

    public bool flipped;

    public GameObject hitboxPrefab;
    
    protected PlayerStateContext _context;

    protected PlayerControls _controls;

    public GameObject playerGO;
    public Player player;

    public Animator animator;

    public float rb_margin=0.02f;

    protected Vector2 _rawMoveInput;

    public DeterministicPhysics customRB;

    public InputBuffer _inputBuffer;

    [Header("Local Multiplayer Settings")]
    public Transform opponentTransform;
    public int playerIndex = 0;

    // In PlayerStateMachine.cs class variables
    [Header("Ground Check Settings")]
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask groundLayer;
    public Player opponent; 

    public void Start()
    {
        AssignOpponent();
    }

    void UpdateFacingDirection()
    {
        if(currentState.StateKey == EPlayerState.Dashing) return;

        if (transform.position.x < opponentTransform.position.x) {
        flipped = false; // Opponent is to my right, so I face Right
        } else {
            flipped = true;  // Opponent is to my left, so I face Left
        }
    }

    protected void Awake()
    {
        _controls = new PlayerControls();

        // 2. BIND TO SPECIFIC DEVICE
        // This ensures P1 only listens to the first controller and P2 to the second.
        if (playerIndex < Gamepad.all.Count)
        {
            // Bind to the specific gamepad
            _controls.devices = new[] { Gamepad.all[playerIndex] };
            Debug.Log($"Player {playerIndex} bound to {Gamepad.all[playerIndex].name}");
        }
        else if (playerIndex == 0 && Keyboard.current != null)
        {
            // Only P1 gets keyboard fallback
            _controls.devices = new[] { Keyboard.current };
            Debug.Log("Player 0 bound to Keyboard");
        }
        else
        {
            // IMPORTANT: Bind to an empty array so they DON'T listen to P1's controller
            _controls.devices = new InputDevice[0]; 
            Debug.Log($"Player {playerIndex} has no device and is disabled.");
        }

        _controls.Enable();

        _controls.Gameplay.Move.performed += ctx => _rawMoveInput = ctx.ReadValue<Vector2>();
        _controls.Gameplay.Move.canceled += ctx => _rawMoveInput = Vector2.zero;



        _context = new PlayerStateContext(playerGO, this, moveSpeed, jumpForce, lowJumpMultiplier, fallMultiplier, angledJump, hitboxPrefab, rb_margin);
        _context.groundCheck = this.groundCheck; 
        _context.groundLayer = this.groundLayer;
        _context.animator = animator;

        _controls.Gameplay.LightAttack.performed   += ctx => { Debug.Log("LightAttack fired!");   _context._buffer.AddButtonPress(InputButtons.LIGHT); };
        _controls.Gameplay.MediumAttack.performed  += ctx => { Debug.Log("MediumAttack fired!");  _context._buffer.AddButtonPress(InputButtons.MEDIUM); };
        _controls.Gameplay.HeavyAttack.performed   += ctx => { Debug.Log("HeavyAttack fired!");   _context._buffer.AddButtonPress(InputButtons.HEAVY); };
        _controls.Gameplay.SpecialAttack.performed += ctx => { Debug.Log("SpecialAttack fired!"); _context._buffer.AddButtonPress(InputButtons.SPECIAL); };


        if (groundCheck == null) Debug.LogError("!!! GROUNDCHECK TRANSFORM IS MISSING IN INSPECTOR !!!");
        
        //_context.StartInputBuffer();

        InitializeStates();

        currentState = States[EPlayerState.Idle];
    }

    // Update is called once per frame
    //public override void FixedUpdate()
    //{
    //    base.FixedUpdate();
    //    _context.customRb.UpdatePhysics(Time.fixedDeltaTime);
    //    Vector2 adj_pos = _context.customRb.position;
    //    adj_pos.y = _context.customRb.position.y - ((_context.customRb.size.y - 1) / 2);
    //    playerGO.transform.position = adj_pos;
    //    
    //    if (player.rev)
    //    {
    //        if (!flipped)
    //        {
    //            playerGO.GetComponent<SpriteRenderer>().flipX = true;
    //            flipped=true;
    //        }
    //    }
    //    else
    //    {
    //        if (flipped)
    //        {
    //            playerGO.GetComponent<SpriteRenderer>().flipX = false;
    //            flipped = false;
    //        }
    //    }
    //    //currentState.UpdateState();
    //    //Debug.Log(Input.GetAxis("MoveVertical"));
    //    }
    //public void Update()
    //{
    //    // Update ground checking
    //    _context.UpdateGroundCheck();
    //    
    //    //UpdateInput();
    //    //DrawBox(transform.position,_context.customRb.size,Color.green);
    //    DrawBox(_context.customRb.position, _context.customRb.size, Color.red);
    //    //Debug.Log(_context._player.isBlocking);
    //}

    private void Update()
    {
        _context.UpdateGroundCheck();
        // Log the raw input to see if the D-pad is actually sending numbers
        if (_rawMoveInput != Vector2.zero) 
        {
            //Debug.Log($"Movement Input Detected: {_rawMoveInput}");
        }

        if (_context._buffer != null)
        {
            _context._buffer.UpdateRawInput(_rawMoveInput);
            _context._buffer_state = _context._buffer.GetBufferArray();
        }
        DrawBox(_context.customRb.position, _context.customRb.size, Color.red);
    }

    private void OnEnable() => _controls.Enable();
    private void OnDisable() => _controls.Disable();

    private void InitializeStates()
    {
        States.Add(EPlayerState.Idle, new Player_Idle(_context,EPlayerState.Idle));
        States.Add(EPlayerState.Walk, new Player_Walk(_context,EPlayerState.Walk));
        States.Add(EPlayerState.Duck, new Player_Duck(_context,EPlayerState.Duck));
        States.Add(EPlayerState.Jump, new Player_Jump(_context,EPlayerState.Jump));
        States.Add(EPlayerState.Attacking, new Player_Attacking(_context, EPlayerState.Attacking));
        States.Add(EPlayerState.Blocking, new Player_Blocking(_context, EPlayerState.Blocking));
        States.Add(EPlayerState.Hit, new Player_Hit(_context, EPlayerState.Hit));
        States.Add(EPlayerState.Knocked, new Player_Knocked(_context, EPlayerState.Knocked));
        States.Add(EPlayerState.Dashing, new Player_Dashing(_context, EPlayerState.Dashing));
        States.Add(EPlayerState.BackDashing, new Player_BackDashing(_context, EPlayerState.BackDashing));
        States.Add(EPlayerState.AirDashing, new Player_Air_Dashing(_context, EPlayerState.AirDashing));
        States.Add(EPlayerState.AirBackDashing, new Player_Air_Back_Dashing(_context, EPlayerState.AirBackDashing));
        currentState = States[EPlayerState.Idle];
    }
    /*{
    private void InititalizeControls()
    {
        _controls.Gameplay.LightAttack.performed += ctx => _context.button_queue.Enqueue(Buttons.light_attack);
    }
    }*/


    public static void SpawnHitbox(GameObject hitboxPrefab,Player player,Vector3 position, Quaternion rotation, Vector2 size, float damage, int blockstun, int hitstun, float blockForce, float hitForce,  float duration, Color color)
    {
        // Debug.Log(duration*60);
        GameObject hitbox = Instantiate(hitboxPrefab, position, rotation);
        
        hitbox.transform.localScale = size;
        Color adj_color = color;
        adj_color.a = 0.2f;
        hitbox.GetComponent<SpriteRenderer>().color = adj_color;

        //hitbox.GetComponent<Hitbox>().damage = damage;  // Set the damage value if needed
        //hitbox.GetComponent<Hitbox>().sourcePlayer = player;

        Hitbox hitboxComponent = hitbox.GetComponent<Hitbox>();

        //hitbox.GetComponent<Hitbox>().hitstun = hitstun;
        //hitbox.GetComponent<Hitbox>().blockstun = blockstun;
        //hitbox.GetComponent<Hitbox>().blockForce = blockForce;
        //hitbox.GetComponent<Hitbox>().hitForce = hitForce;
    
        hitboxComponent.sourceTransform = player.transform; 

        hitboxComponent.damage = damage; 
        hitboxComponent.hitstun = hitstun;
        hitboxComponent.blockstun = blockstun;
        hitboxComponent.blockForce = blockForce;
        hitboxComponent.hitForce = hitForce;

        Destroy(hitbox, duration);
    }

    private void LightAttack()
    {
        //Debug.Log("Light attack pressed");
    }
    
    public void DrawBox(Vector2 position, Vector2 size,Color color)
    {
        Vector2 br = new Vector2(position.x + size.x / 2, position.y - size.y / 2);
        Vector2 bl = new Vector2(position.x - size.x / 2, position.y - size.y / 2);
        Vector2 tr = new Vector2(position.x + size.x / 2, position.y + size.y / 2);
        Vector2 tl = new Vector2(position.x - size.x / 2, position.y + size.y / 2);
        Debug.DrawLine(bl, br, color,0.01f); // bottom left to bottom right
        Debug.DrawLine(bl, tl, color, 0.01f);
        Debug.DrawLine(br, tr, color, 0.01f);
        Debug.DrawLine(tl, tr, color, 0.01f);
    }

    public override void FixedUpdate()
    {
        // 1. Advance the input buffer by one frame
        if (_context._buffer != null)
        {
            _context._buffer.Tick();
        }

        if (Input.GetKeyDown(KeyCode.Tab))
        {
            _context._buffer.DebugHistory(flipped);
        }

        if (currentState.StateKey == EPlayerState.Idle || currentState.StateKey == EPlayerState.Walk)
        {
            if (_context._buffer.CheckDash(flipped))EPlayerState.Attacking
            {
                TransitionToState(EPlayerState.Dashing); 
                return; 
            }
            if (_context._buffer.CheckBackDash(flipped))
            {
                TransitionToState(EPlayerState.BackDashing);
            }
        }

        

        if (_context._buffer.CheckDash(flipped) ) //|| _context._buffer.CheckBackDash(flipped)
        {
            if (_context.isGrounded)
            {
                Debug.Log("Dashing while on ground I guess");   
            }
            else if (!_context.HasAirDashed) 
            {
                _context.HasAirDashed = true;
                TransitionToState(EPlayerState.AirDashing);
            }
        }

        if (_context._buffer.CheckBackDash(flipped))
        {
            if (_context.isGrounded)
            {
                Debug.Log("Back Dashing while on ground I guess");   
            }
            else if (!_context.HasAirDashed) 
            {
                _context.HasAirDashed = true;
                TransitionToState(EPlayerState.AirBackDashing);
            }
        }

        // 2. Update visuals and state logic
        
        if(currentState.StateKey != EPlayerState.Dashing)
        {
            UpdateFacingDirection();    
        }
        
  
        EPlayerState next = currentState.GetNextState();
        if (!next.Equals(currentState.StateKey))
        {
            Debug.Log($"[DEBUG] State Machine transitioning from {currentState.StateKey} to {next}");
        }
        // base.FixedUpdate() runs currentState.UpdateState() 
        // This is where Player_Walk and Player_Idle now read the buffer!
        base.FixedUpdate();

        // 3. Physics Simulation
        float TICK_RATE = 1f / 60f; 
        _context.customRb.UpdatePhysics(TICK_RATE);

        if (_context.customRb.position.y < -0.5f) 
        {
            _context.customRb.position.y = -0.5f;
            _context.customRb.velocity.y =  0f; 
        }
        // 4. Sync Visuals
        playerGO.transform.position = new Vector3(_context.customRb.position.x, _context.customRb.position.y, 0);
    }

    void AssignOpponent()
    {
        Player[] allPlayers = FindObjectsOfType<Player>();

        foreach (Player p in allPlayers)
        {
            if (p != this.player) 
            {
                this.opponent = p;
                this.opponentTransform = p.transform;
                break;
            }
        }
    }
    // Add this to PlayerStateMachine.cs
    private void OnDrawGizmos()
    {
        if (groundCheck != null)
        {
            Gizmos.color = Color.red;
            // Match the radius used in PlayerStateContext (0.2f)
            Gizmos.DrawWireSphere(groundCheck.position, 0.2f);
        }
    }

}
