using UnityEngine;
using UnityEngine.Audio;

public class Enemy_Behavior : MonoBehaviour
{
    [Header("Stat")]
    [SerializeField]private int m_HP = 3;

    [Header("Stat")]
    private Interface_PointsMinus m_interfacePointsMinus;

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
