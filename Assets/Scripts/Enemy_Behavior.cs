using UnityEngine;
using UnityEngine.AI;
using UnityEngine.Audio;

public class Enemy_Behavior : MonoBehaviour
{
    [Header("Stat")]
    [SerializeField]private int m_HP = 3;

    [Header("Refs")]
    [SerializeField] private Player_Behavior m_player;
    private NavMeshAgent m_agent;
    private Interface_PointsMinus m_interfacePointsMinus;
    [SerializeField] private bool m_isStatic = true;
    private bool m_isAttacking;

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
            Attack();
        }
    }
    private void Update()
    {
        if (m_isAttacking)
        {
            m_agent.destination = m_player.transform.position;
            m_agent.transform.LookAt(m_player.transform.position);
        }
    }
    private void Attack()
    {
        m_isAttacking = true;
    }
    public void Damage(int damage)
    {
        m_HP--;
        m_interfacePointsMinus.TextLogic(damage);

        if (m_HP <= 0)
        {
            m_HP = 0;

            gameObject.layer = 0;

            Death();
        }
    }

    void Death()
    {
        PlaySound(m_zombieDies);
        m_Animator.Play("Z_Die2");
    }
    void PlaySound(AudioClip clip)
    {
        m_audioSource.PlayOneShot(clip);
    }
}
