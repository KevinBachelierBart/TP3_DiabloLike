using System.Collections;
using UnityEngine;

public class Crate_Behavior : MonoBehaviour//LLM POUR LA PARTIE RIGIDBODY!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
                                           //Je ne connaissais pas explosion Force Sinon le reste cest moi
{
    [Header("HP & DistanceToShoot")]
    [SerializeField] private int m_HP = 3;
    //public int m_distanceMaxToShoot = 5;

    [Header("INSTANCES")]
    [SerializeField] private GameObject m_intactCrate;
    [SerializeField] private GameObject m_crateExplosion;
    
    [Header("Explosion Settings")]
    [SerializeField]
    private bool m_exploseAtStart = false;
    [SerializeField] private float m_explosionForce = 5f;
    [SerializeField] private float m_explosionRadius = 5f;
    [SerializeField] private float m_upwardsModifier = 0f;

    [SerializeField] private float m_delayDestroy = 2;

    private Rigidbody[] m_pieces;

    public void DamageCrate(int damage)
    {
        m_HP--;
        if(m_HP <= 0)
        {
            DestroyCrate();
        }
    }

    private void DestroyCrate()
    {
        m_intactCrate.SetActive(false);
        m_crateExplosion.SetActive(true);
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
}
