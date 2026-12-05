using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class Enemy_Behavior : MonoBehaviour
{
    [Header("Stat")]
    [SerializeField]private int m_HP = 3;
    [SerializeField] private int m_damageValue = 1;

    [Header("Refs")]
    [SerializeField] private Player_Behavior m_player;
    private NavMeshAgent m_agent;
    private Interface_PointsMinus m_interfacePointsMinus;
    [SerializeField] private bool m_isStatic = true;
    private bool m_isReachingTarget;
    private bool m_isAttacking = false;

    [Header("Audio")]
    private Animator m_Animator;

    [Header("Audio")]
    [SerializeField] private AudioClip m_zombieHurt;
    [SerializeField] private AudioClip m_zombieDies;
    private AudioSource m_audioSource;
    void Start()
    {
        m_audioSource = GetComponent<AudioSource>();
        m_Animator = GetComponent<Animator>();
        m_interfacePointsMinus = GetComponent<Interface_PointsMinus>();
        m_agent = GetComponent<NavMeshAgent>();

        if (!m_isStatic)
        {
            ReachPlayer();
        }
    }
    private void Update()
    {
        if (m_isReachingTarget)
        {
            m_agent.destination = m_player.transform.position;
            m_agent.transform.LookAt(m_player.transform.position);

            if (Vector3.Distance(m_agent.transform.position, m_player.transform.position) < m_agent.stoppingDistance)
            {
                
                m_isAttacking = true;
            }
            else
            {
                m_isAttacking = false;
                m_Animator.SetBool("isAttacking", false);
            }

            if (m_isAttacking)
            {
                m_Animator.SetBool("isAttacking", true);
            }
        }
    }
    private void ReachPlayer()
    {
        m_isReachingTarget = true;
    }
    public void TakeDamage(int damage)
    {
        m_HP--;
        m_interfacePointsMinus.TextLogic(damage);

        m_audioSource.PlayOneShot(m_zombieHurt);

        if (m_HP <= 0)
        {
            m_HP = 0;

            gameObject.layer = 0;

            Death();
        }
    }

    void Death()
    {
        m_isAttacking = false;
        m_isReachingTarget = false;
        PlaySound(m_zombieDies);
        m_Animator.Play("Z_Die2");

        Collider collider = GetComponent<Collider>();
        collider.enabled = false;
        gameObject.layer = LayerMask.NameToLayer("Default");

    }
    void PlaySound(AudioClip clip)
    {
        m_audioSource.PlayOneShot(clip);
    }

    public void DamagePlayer()
    {
        m_player.TakeDamage(m_damageValue);
    }
}
