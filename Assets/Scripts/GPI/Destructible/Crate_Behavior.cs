using System.Collections;
using TMPro;
using UnityEngine;

public class Crate_Behavior : MonoBehaviour//LLM POUR LA PARTIE RIGIDBODY!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                                           //Je ne connaissais pas explosion Force Sinon le reste cest moi
{
    [Header("HP & DistanceToShoot")]
    [SerializeField] private int m_HP = 3;

    [Header("INSTANCES")]
    [SerializeField] private GameObject m_intactCrate;
    [SerializeField] private GameObject m_crateExplosion;
    private Interface_PointsMinus m_interfaceMinusPoints;

    [Header("Inside The Crate")]
    [SerializeField] private bool m_isCrateFull = false;
    [SerializeField] private GameObject m_item;
    private Vector3 m_itemPosition;

    [Header("Explosion Settings")]
    //[SerializeField] private bool m_exploseAtStart = false;
    [SerializeField] private float m_explosionForce = 5f;
    [SerializeField] private float m_explosionRadius = 5f;
    [SerializeField] private float m_upwardsModifier = 0f;

    [SerializeField] private float m_delayDestroy = 2;

    private Rigidbody[] m_pieces;

    [Header("SOUND")]
    private AudioSource m_soundCrateDestroyed;

    private void Start()
    {
        //m_startPositionText = m_text.transform.position;
        m_soundCrateDestroyed = GetComponent<AudioSource>();
        m_interfaceMinusPoints = GetComponent<Interface_PointsMinus>();

        if (m_isCrateFull)
        {
            m_itemPosition = transform.position;
        }
    }
   
    public void DamageCrate(int damage)
    {
        m_HP--;

        if (m_HP > 0)
        {
            m_interfaceMinusPoints.TextLogic(damage);
        }
        else
        {
            DestroyCrate();
        }
    }

    private void DestroyCrate()
    {
        m_intactCrate.SetActive(false);
        m_crateExplosion.SetActive(true);
        m_soundCrateDestroyed.Play();
        StartExplosion();
    }

    public void StartExplosion()
    {
        //LLM ci bas
        m_pieces = m_crateExplosion.GetComponentsInChildren<Rigidbody>();

        foreach (Rigidbody piece in m_pieces)
        {
            piece.isKinematic = false;
            piece.useGravity = true;

            piece.AddExplosionForce(
                m_explosionForce,
                transform.position,
                m_explosionRadius,
                m_upwardsModifier,
                ForceMode.Impulse
            );
        }
        //LLM ci haut
        ShowItem();

        gameObject.layer = LayerMask.NameToLayer("Default");

        StartCoroutine(DestroyFragments());
    }


    private IEnumerator DestroyFragments()
    {
        yield return new WaitForSeconds(m_delayDestroy);

        foreach (Rigidbody Rigidbodies in m_pieces)
        {
            Destroy(Rigidbodies.gameObject);
        }
        Destroy(this.gameObject);
    }

    private void ShowItem()
    {
        Instantiate(m_item, m_itemPosition, Quaternion.identity);
    }
}
