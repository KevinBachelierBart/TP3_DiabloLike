
using System.Collections;
using UnityEngine;

public class CrateExplosion : MonoBehaviour //LLM POUR LA PARTIE RIGIDBODY!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
    //Je ne connaissais pas explosion Force
{
    [Header("Explosion Settings")]
    [SerializeField]
    private bool m_exploseAtStart = false;
    [SerializeField] private float m_explosionForce = 300f;
    [SerializeField] private float m_explosionRadius = 3f;
    [SerializeField] private float m_upwardsModifier = 1.5f;
    
    [SerializeField] private float m_delayDestroy = 2;

    private Rigidbody[] m_pieces;

    [ContextMenu("Debug")]//---|
    private void DebugExplosion()//---------|
    {//-----------------------------------|
        StartExplosion();//----------------------|
    }//-----------------------------------|
    //---------------DEBUG----------------|

    private void Start()
    {
        if (m_exploseAtStart)
        {
            StartExplosion();
        }
    }
    public void StartExplosion()
    {
        m_pieces = GetComponentsInChildren<Rigidbody>();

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
