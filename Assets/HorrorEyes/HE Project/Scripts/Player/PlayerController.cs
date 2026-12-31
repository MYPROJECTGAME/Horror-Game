using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityStandardAssets.CrossPlatformInput;
using UnityEngine.UI;


public class PlayerController : MonoBehaviour {

    private const float PcMovementSpeedMultiplier = 0.4f;

    [Header("GeneralSettings")]
    [Tooltip("Object with GameControll.cs script")]
    public GameControll gameControll;
    [HideInInspector]
    public Inventory inventory;

    [Header("PlayerSettings")]
    [Tooltip("Player walk speed")]
    public float walkSpeed;
    [Tooltip("Player run speed")]
    public float runSpeed;
    [Tooltip("Player crouch speed")]
    public float crouchSpeed;
    [HideInInspector]
    public bool locked;
    [HideInInspector]
    public bool lockedByDying;
    private CharacterController characterController;
    private float moveSpeed;
    [HideInInspector]
    public bool playerMoving;
    [HideInInspector]
    public bool m_enemySeePlayer;

    [Header("Stamina Settings")]
    public Image m_staminaBar;
    public GameObject m_runArrownImage;
    public float m_stamina = 100;
    public float m_maxStamina = 100;
    [HideInInspector]
    public bool m_unlimitedStamina = false;
    public float m_staminaConsumptionSpeed;
    public float m_staminaRecoverySpeed;
    bool m_staminaRecovery;
    [HideInInspector]
    public bool m_running;

    [Header("CameraSettings")]
    [Tooltip("Mouse Sensetivity value")]
    public float mouseSensetivity;
    [Tooltip("Main camera transform")]
    public Transform cameraTransform;
    private float clampX;
    private float clampY;
    [Header("Look Smoothing")]
    [Tooltip("Smoothing factor for camera rotation. Higher = sharper, lower = smoother")]
    public float lookSmoothFactor = 30f;
    private float m_currentMouseX = 0f;
    private float m_currentMouseY = 0f;

    [Header("Camera Animations")]
    [Tooltip("Camera animation gameobject")]
    public Animation cameraAnimation;
    [Tooltip("Camera hit animation name")]
    public string cameraHitAnimName;
    [Tooltip("Camera idle animation name")]
    public string cameraIdleAnimName;
    [Tooltip("Camera move animation name")]
    public string cameraMoveAnimName;


    [Header("CrouchSettings")]  
    private float lerpSpeed  = 10f;
    [Tooltip("Player character controller normal height")]
    public float normalHeight;
    [Tooltip("Player character controller crouch height")]
    public float crouchHeight;
    [Tooltip("Player camera normal offset")]
    public float cameraNormalOffset;
    [Tooltip("Player camera crouch offset")]
    public float cameraCrouchOffset;
    [Tooltip("Player obstacle layers")]
    public LayerMask obstacleLayers;
    [Tooltip("Clamp camera axis")]
    public Vector2 clampXaxis;
    public Vector2 clampYaxis;
    [HideInInspector]
    public bool crouch = false;


    [Header("Sounds Settings")]
    public AudioSource m_breathAS;
    [Tooltip("Foot steps sounds")]
    public AudioClip[] footSteps;
    public AudioClip dyingSound;
    [HideInInspector]
    public AudioSource AS;

    [Header("Third Person Model Settings")]
    public Animator m_TPS_Player;


    private void Awake()
    {
        m_runArrownImage.SetActive(m_running);
        AS = GetComponent<AudioSource>();
        inventory = GetComponent<Inventory>();
        characterController = GetComponent<CharacterController>();
        clampX = 0f;
        moveSpeed = walkSpeed;


    }

    private void Update()
    {
        PlayerStates();
        if (!locked && !lockedByDying)
        {
            CameraRotation();       
            Movement();
            Controll();
            Stamina();
   
        }else
        {
            m_TPS_Player.SetFloat("DirectionY",0, 0.2f, Time.deltaTime);
            m_TPS_Player.SetFloat("DirectionX", 0, 0.2f, Time.deltaTime);
            m_TPS_Player.SetBool("Crouch", crouch);
            m_TPS_Player.SetBool("Run", m_running);
        }
    }

    public void SetRun()
    {
     
        if (!m_running && !m_staminaRecovery)
        {
            m_running = true;
            m_runArrownImage.SetActive(m_running);

            if (!crouch)
            {
                moveSpeed = runSpeed;
            }
        }else
        {
            m_running = false;
            m_runArrownImage.SetActive(m_running);

            if (!crouch)
            {
                moveSpeed = walkSpeed;
            }else
            {
                moveSpeed = crouchSpeed;
            }
        }
    }

    private void Stamina()
    {

        m_staminaBar.fillAmount = m_stamina / 100f;

        if(m_running && !crouch)
        {
            if (characterController.velocity.magnitude > 3.5f && !m_unlimitedStamina)
            {
                m_stamina -= m_staminaConsumptionSpeed * Time.deltaTime;
                if (m_stamina <= 0 )
                {
                    m_running = false;
                    m_runArrownImage.SetActive(m_running);
                    m_staminaRecovery = true;
                    m_staminaBar.color = Color.red;
                    if(!crouch)
                    {
                        moveSpeed = walkSpeed;
                    }else
                    {
                        moveSpeed = crouchSpeed;
                    }
                }
            }else
            {
                if (m_stamina < m_maxStamina)
                {
                    m_stamina += m_staminaRecoverySpeed * Time.deltaTime;
                    if(m_stamina >= m_maxStamina)
                    {
                        m_staminaRecovery = false;
                        m_staminaBar.color = Color.green;
                    }
                }
            }
        }else
        {
            if(m_stamina < m_maxStamina)
            {
                m_stamina += m_staminaRecoverySpeed * Time.deltaTime;
                if (m_stamina >= m_maxStamina)
                {
                    m_staminaBar.color = Color.green;
                    m_staminaRecovery = false;
                }
            }
        }
    }

    private void PlayerStates()
    {
        if(m_enemySeePlayer)
        {
            if(m_breathAS.volume < 1)
            {
                m_breathAS.volume += 0.5f * Time.deltaTime;
            }
        }else
        {
            if (m_breathAS.volume > 0)
            {
                m_breathAS.volume -= 0.15f * Time.deltaTime;
            }
        }
    }

    private void Controll()
    {
           
        float newHeight = crouch ? crouchHeight : normalHeight;
        characterController.height = Mathf.Lerp(characterController.height, newHeight, Time.deltaTime * lerpSpeed);

        characterController.center = Vector3.down * (normalHeight - characterController.height) / 2.0f;

        float newCamPos = crouch ? cameraCrouchOffset : cameraNormalOffset;
        Vector3 newPos = new Vector3(cameraTransform.localPosition.x, newCamPos, cameraTransform.localPosition.z);
        cameraTransform.localPosition = Vector3.Lerp(cameraTransform.localPosition, newPos, Time.deltaTime *  lerpSpeed);

        if(CrossPlatformInputManager.GetButtonDown("Run") || Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift))
        {
            SetRun();
        }

        if (CrossPlatformInputManager.GetButtonDown("Crouch") || Input.GetKeyDown(KeyCode.C) || Input.GetKeyDown(KeyCode.LeftControl))
        {
            SetCrouch();
        }

    }

    public void CatchPlayer(int state)
    {
        if (state == 1)
        {
            gameControll.ResetPlayerStates();
            m_breathAS.gameObject.SetActive(false);
            StopAllCoroutines();
            locked = true;
            lockedByDying = true;
            characterController.height = normalHeight;
            cameraTransform.localPosition = new Vector3(0f, cameraNormalOffset, 0f);
            crouch = false;
            moveSpeed = walkSpeed;
        }

        if(state == 2)
        {
            if (dyingSound)
            {
                AS.PlayOneShot(dyingSound);
            }
            gameControll.ScreenFade(2);
        }


    }

    private void Movement()
    {
        float inputX = CrossPlatformInputManager.GetAxis("Horizontal");
        float inputY = CrossPlatformInputManager.GetAxis("Vertical");

        if (Mathf.Approximately(inputX, 0f)) inputX = Input.GetAxis("Horizontal");
        if (Mathf.Approximately(inputY, 0f)) inputY = Input.GetAxis("Vertical");

        Vector2 inputDir = new Vector2(inputX, inputY);
        if (inputDir.sqrMagnitude > 1f) inputDir.Normalize();

        bool isMobile = Application.isMobilePlatform || (gameControll != null && gameControll.m_mobileTouchInput);
        float currentMoveSpeed = isMobile || m_running ? moveSpeed : moveSpeed * PcMovementSpeedMultiplier;
        Vector3 forvardMove = transform.forward * (inputDir.y * currentMoveSpeed);
        Vector3 sideMove = transform.right * (inputDir.x * currentMoveSpeed);
        characterController.SimpleMove(forvardMove + sideMove);

        m_TPS_Player.SetFloat("DirectionY", inputDir.x * currentMoveSpeed, 0.2f, Time.deltaTime);
        m_TPS_Player.SetFloat("DirectionX", inputDir.y * currentMoveSpeed, 0.2f, Time.deltaTime);
        m_TPS_Player.SetBool("Crouch", crouch);
        m_TPS_Player.SetBool("Run", m_running);

        if (characterController.velocity.magnitude > 0.5f)
        {
            playerMoving = true;
            cameraAnimation.Play(cameraMoveAnimName);
            cameraAnimation[cameraMoveAnimName].speed = characterController.velocity.magnitude / 3;       
        }
        else
        {
            playerMoving = false;
            cameraAnimation.Play(cameraIdleAnimName);         
        }
    }

    private void CameraRotation()
    {
        bool isMobile = Application.isMobilePlatform || (gameControll != null && gameControll.m_mobileTouchInput);
        float mouseX = 0f;
        float mouseY = 0f;
        float dt = Time.deltaTime;

        if (isMobile)
        {
            // === MOBILE CAMERA ROTATION ===
            // Read strictly from touch input virtual axes (NEVER fallback to Input.GetAxis to prevent pulling back)
            float touchX = CrossPlatformInputManager.GetAxis("Mouse X");
            float touchY = CrossPlatformInputManager.GetAxis("Mouse Y");

            // Balanced mobile sensitivity (default mouseSensetivity is ~100-200)
            float sensMultiplier = (mouseSensetivity > 0f) ? (mouseSensetivity / 100f) : 1f;

            // Direct smooth rotation (0.16f is the ideal responsive sweet spot)
            float targetTouchX = touchX * 0.16f * sensMultiplier;
            float targetTouchY = touchY * 0.16f * sensMultiplier;

            // Moderate smoothing: eliminates jitter without any rubber-band lag
            m_currentMouseX = Mathf.Lerp(m_currentMouseX, targetTouchX, Mathf.Clamp01(dt * 35f));
            m_currentMouseY = Mathf.Lerp(m_currentMouseY, targetTouchY, Mathf.Clamp01(dt * 35f));

            if (Mathf.Abs(m_currentMouseX) < 0.0001f) m_currentMouseX = 0f;
            if (Mathf.Abs(m_currentMouseY) < 0.0001f) m_currentMouseY = 0f;

            mouseX = m_currentMouseX;
            mouseY = m_currentMouseY;
        }
        else
        {
            // === PC CAMERA ROTATION (UNTOUCHED) ===
            float rawMouseX = CrossPlatformInputManager.GetAxis("Mouse X");
            float rawMouseY = CrossPlatformInputManager.GetAxis("Mouse Y");

            if (Mathf.Approximately(rawMouseX, 0f)) rawMouseX = Input.GetAxis("Mouse X");
            if (Mathf.Approximately(rawMouseY, 0f)) rawMouseY = Input.GetAxis("Mouse Y");

            // Target rotation rate
            float targetMouseX = rawMouseX * (mouseSensetivity * 2f);
            float targetMouseY = rawMouseY * (mouseSensetivity * 2f);

            // Smooth filter to eliminate jitter and micro-stutters
            if (lookSmoothFactor > 0f)
            {
                float t = Mathf.Clamp01(dt * lookSmoothFactor);
                m_currentMouseX = Mathf.Lerp(m_currentMouseX, targetMouseX, t);
                m_currentMouseY = Mathf.Lerp(m_currentMouseY, targetMouseY, t);
            }
            else
            {
                m_currentMouseX = targetMouseX;
                m_currentMouseY = targetMouseY;
            }

            if (Mathf.Abs(m_currentMouseX) < 0.001f) m_currentMouseX = 0f;
            if (Mathf.Abs(m_currentMouseY) < 0.001f) m_currentMouseY = 0f;

            mouseX = m_currentMouseX * dt;
            mouseY = m_currentMouseY * dt;
        }

        // Pitch clamp (clean, smooth, no snapping)
        clampX -= mouseY;
        clampX = Mathf.Clamp(clampX, clampXaxis.x, clampXaxis.y);

        // Set camera pitch directly without gimbal lock
        cameraTransform.localRotation = Quaternion.Euler(clampX, 0f, 0f);

        // Rotate player body horizontally
        transform.Rotate(Vector3.up * mouseX, Space.World);

        // Spine animation for third-person model
        if (m_TPS_Player != null)
        {
            m_TPS_Player.SetFloat("SpineAngle", -clampX * 1.3f, 0.2f, dt);
        }
    }

    private void ClampXAxis(float value)
    {
        Vector3 camEuler = cameraTransform.eulerAngles;
        camEuler.x = value;
        cameraTransform.eulerAngles = camEuler;
    }

    private void ClampYAxis(float value)
    {
        Vector3 camEuler = transform.eulerAngles;
        camEuler.y = value;
        transform.eulerAngles = camEuler;
    }

    public void SetCrouch()
    {
        
            if (!crouch)
            {
                crouch = true;
                moveSpeed = crouchSpeed;
            }
            else
            {
                if (CheckDistance() > normalHeight)
                {
                    crouch = false;
                    if (!m_running)
                    {
                        moveSpeed = walkSpeed;
                    } else
                    {
                        moveSpeed = runSpeed;
                    }
                }
            }
        
    }

    private float CheckDistance()
    {
        Vector3 pos = transform.position + characterController.center - new Vector3(0, characterController.height / 2, 0);
        RaycastHit hit;
        if (Physics.SphereCast(pos, characterController.radius, transform.up, out hit, 10, obstacleLayers))
        {
            return hit.distance;
        }
        else
            return 3;
    }

    public void FootStepPlay()
    {
        int r = Random.Range(1, footSteps.Length);
        AS.volume = moveSpeed / 6;
        AS.PlayOneShot(footSteps[r]);
    }


}



