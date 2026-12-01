using System.Collections;
using TMPro;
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

    [Header("TMP")]
    [SerializeField] private TextMeshPro m_text;
    [SerializeField] private float m_endPositionInterval = 0.2f;
    private float m_timer;
    private bool m_textIsMoving = false;
    private Vector3 m_startPositionText;
    private Vector3 m_endPositionText;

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
        m_startPositionText = m_text.transform.position;
        m_soundCrateDestroyed = GetComponent<AudioSource>();
    }
    private void Update()
    {
        if (m_textIsMoving)
        {
            m_timer += Time.deltaTime;
            m_text.transform.position = Vector3.Lerp(m_text.transform.position, m_endPositionText, m_timer/10);//Hardcoder volontairement

            Color color = m_text.color;
            color.a = Mathf.Lerp(color.a, 0f, Time.deltaTime * 5f);//Idem ici
            m_text.color = color;

            if (color.a < 0.01f)
            {
                color.a = 0f;
                m_text.color = color;
            }
            if (m_text.transform.position == m_endPositionText)
            {
                m_text.gameObject.SetActive(false);
                color.a = 1f;
                m_text.color = color;
                m_text.transform.position = m_startPositionText;

                m_textIsMoving = false;

            }
        }

    }
    public void DamageCrate(int damage)
    {
        m_HP--;

        if (m_HP > 0)
        {
            TextLogic(damage);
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

        StartCoroutine(DestroyFragments());
    }

    void TextLogic(int damage)
    {
        m_text.gameObject.SetActive(true);

        m_text.text = "-" + damage.ToString();

        m_endPositionText = m_startPositionText + new Vector3(0, m_endPositionInterval, 0);
        m_textIsMoving = true;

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
