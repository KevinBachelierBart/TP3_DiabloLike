using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;
using static UnityEngine.GraphicsBuffer;


public class Player_Behavior : MonoBehaviour
{
    [Header("INPUTS")]
    [SerializeField] private InputActionAsset m_inputAction;
    private InputAction m_aim;
    private InputAction m_leftClick;

    [Header("REFS")]
    private GameObject m_currentDestructibleObjectHit;

    [Header("STATEMACHINE")]//For Animation mainly
    [SerializeField] private m_enumStateMachine m_stateMachine;
    public enum m_enumStateMachine 
    
    {
        Idle,
        Walking,
        Aiming,
        Shooting,
        Interacting
    };

    [SerializeField] private string m_actionToDo = "N/A";//Permet la gestion des postActions

    [Header("NAVMESH")]
    private NavMeshAgent m_agent;
    [SerializeField] private NavMeshSurface m_navMeshSurface;

    [Header("DESIGN")]
    [SerializeField] private bool m_canMove = true;
    private bool m_canClick = true;
    [SerializeField] private bool m_isMoving = false;
    private float m_DistanceMaxShoot = 5f;



    private Interactable_Logic m_interactableScript;
    [Space(10)]
    [Header("ANIMATION & VISUAL")]
    private Animator m_animator;
    [SerializeField] private ParticleSystem m_clickEffect;
    [SerializeField] private MouseAndCursor_Manager m_mouseAndCursorManager;

    [Header("SOUNDS")]
    [SerializeField] private AudioSource m_sound1911;

    //[Header("----------------------DEBUG-------------------------------")]
    //public GameObject m_gameObject;
    void Start()
    {
        m_aim = m_inputAction.FindAction("Aim");
        m_leftClick= m_inputAction.FindAction("Move");

        m_animator = GetComponent<Animator>();

        m_agent = GetComponent<NavMeshAgent>();

        SwitchEnumTo(m_enumStateMachine.Idle);

        m_isMoving = false;

        m_actionToDo = "N/A";
    }

    void Update()
    {
        #region Aiming (HOLD)
        if (m_aim.IsPressed())
        {
            if(m_stateMachine == m_enumStateMachine.Idle)
            {
                m_animator.SetBool("isAiming", true);
                LookAtCursor();

                SwitchEnumTo(m_enumStateMachine.Aiming);
            }
            else
            {
                Debug.LogWarning("Can't aim while doing something else than Idle");
            }
        }
        
        #endregion

        #region When Moving
        if (m_isMoving)
        {
            m_stateMachine = m_enumStateMachine.Walking;
            m_animator.SetBool("isWalking", true);

            if (m_agent.remainingDistance <= m_agent.stoppingDistance)
            {
                m_isMoving = false;
                m_stateMachine = m_enumStateMachine.Idle;
                m_animator.SetBool("isWalking", false);

                CheckActionToDo(m_actionToDo);
            }
        }
        #endregion

        #region LeftClick
        if (m_leftClick.WasPressedThisFrame())
        {
            if (m_canClick)
            {
                Ray rayFromCamera = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
                RaycastHit hit;

                int mouseRaycastMask = ~LayerMask.GetMask("IgnoreMouseRaycast");//Exclu ce layer lors du raycasting
                                                                                //1h à chercher cette logique pour qu'un LLM me la donne en 1min...
                if (Physics.Raycast(rayFromCamera, out hit, 100f, mouseRaycastMask))
                {
                    CheckClick(hit);
                }
            }
            else
            {
                Debug.Log("Tu ne peux pas cliquer");
            }
            
        }
        #endregion
    }

    //----------------ACTION ON CLICK------------------
    #region ACTION ON CLICK
    void CheckClick(RaycastHit hit)
    {
        //Ground
        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            MoveOnGround(hit);
            
            //Particle effect
            m_clickEffect.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            m_clickEffect.transform.position = hit.point;
            m_clickEffect.Play();
        }

        //Interactable
        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Interactable"))
        {
            ClickInteractable(hit);
        }

        //Destructible
        if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Destructible"))
        {
            MoveAndShoot(hit);
        }
    }

    void MoveOnGround(RaycastHit hit)
    {
        //Agent moving
        m_agent.destination = hit.point;
        m_agent.transform.LookAt(hit.point);

        m_isMoving = true;
    }

    void ClickInteractable(RaycastHit hit)
    {
        m_actionToDo = "Interactable";
        m_stateMachine = m_enumStateMachine.Interacting;

        m_interactableScript = hit.collider.GetComponent<Interactable_Logic>();
        if (m_interactableScript != null)
        {
            m_agent.destination = m_interactableScript.m_interactablePoint;
            m_agent.transform.LookAt(m_interactableScript.m_interactablePoint);

            m_isMoving = true;
        }

    }

    void MoveAndShoot(RaycastHit hit)
    {
        m_currentDestructibleObjectHit = hit.collider.gameObject;
        Vector3 ObjectHitPos = m_currentDestructibleObjectHit.transform.position;

        float DistancePlayerObject = Vector3.Distance(transform.position, ObjectHitPos);
        
        
        
        if (DistancePlayerObject <= m_DistanceMaxShoot)
        {
            Debug.Log("tu peux tirer car tu es a " + DistancePlayerObject + "m de la cible");
            //m_stateMachine = m_enumStateMachine.Shooting;

        }
        else
        {
            Debug.Log("Tu avances vers la crate");
            //Si distance trop grande Avancer

            Vector3 direction = (transform.position - ObjectHitPos).normalized;
            Vector3 destination = ObjectHitPos + direction * (m_DistanceMaxShoot-0.0001f);
            hit.point = destination;

            m_actionToDo = "Destructible";
            MoveOnGround(hit);

            //Des choses a faire ici mais apres le deplacement
        }



        Crate_Behavior DestructibleScript = hit.collider.GetComponent<Crate_Behavior>();
        if (DestructibleScript != null)
        {
            float DistancePlayerDestructible = Vector3.Distance(transform.position, DestructibleScript.transform.position);
            if (DistancePlayerDestructible <= m_DistanceMaxShoot)
            {
                Debug.Log("tu peux tirer car tu es a " + DistancePlayerDestructible + "m de la cible");
                m_stateMachine = m_enumStateMachine.Shooting;

            }
            else
            {
                Debug.Log("Tu ne peux pas tirer car tu es plus loin que " + m_DistanceMaxShoot + "m");
                //Si distance trop grande Avancer
            }

        }
    }

    void Shoot(Transform TargetPosition)//Va devoir devenir une coroutine
    {
        //SwitchEnumTo(m_enumStateMachine.Aiming);

        transform.LookAt(TargetPosition);
        m_animator.SetBool("isAiming", true);

        m_animator.SetBool("isShooting", true);
        SwitchEnumTo(m_enumStateMachine.Shooting);
    }
    #endregion
    //-------------------------------------------------

    void CheckActionToDo(string ActionToDo)//Will play when arrived at destination
    {
        if (ActionToDo == "N/A")
        {
            Debug.LogWarning("Tu n'as assigne aucune action");
        }
        if (ActionToDo == "Interactable")
        {
            //Debug.LogWarning("ActionToDo = Interactable");
            
            if (m_interactableScript != null)
            {
                m_interactableScript.m_InteractableEvent.Invoke();//All interactable things to do will be here
                
                if (m_interactableScript.m_isInteractableOnce)
                {
                    m_interactableScript.gameObject.layer = LayerMask.NameToLayer("Default");
                }

                //Cursor
                m_mouseAndCursorManager.DisableCursor();
                m_canClick = false;

                m_interactableScript = null;
            }
        }

        if (ActionToDo == "Destructible")
        {
            Shoot(m_currentDestructibleObjectHit.transform);
        }
    }

    public void PostActionInteracting()
    {
        
    }



    void LookAtCursor()//Pour le aiming - PETE
    {
        Vector3 target = GetWorldMousePosition();
        target.y = transform.position.y;

        transform.LookAt(target);
    }

    private Vector3 GetWorldMousePosition()
    {
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        //Je comprends que je fais un ray qui a une originie et une direction dans une 3D et
        //je tranforme la position 2d de la souris EN un ray 3D
        //On peut voir le ray comme une droite infinie ? 
        //ray = rayon qui part de la camera vers la souris.

        //LLM CI DESSOUS
        Plane groundPlane = new Plane(Vector3.up, transform.position);//Creation dun plane horizontal

        if (groundPlane.Raycast(ray, out float distance))
        {
            return ray.GetPoint(distance);//Renvoie-moi sa position en 3D 
        }

        return transform.position;
        //LLM CI DESSUS
    }


    public void EndAnimationShooting()
    {
        SwitchEnumTo(m_enumStateMachine.Aiming);
        m_animator.SetBool("isShooting", false);
    }

    public void EndAnimationAiming()
    {
            //m_animator.SetBool("isAiming", false);
        //A VOIR SI UTILE
    }

    public void EndAnimationInteracting()
    {
        m_mouseAndCursorManager.EnableCursor();
        m_canClick = true;
    }
    
    
    //Util
    public void SwitchEnumTo(m_enumStateMachine newState)
    {
        m_stateMachine = newState;
    }

}
