using UnityEngine;

public class ObjectGlow : MonoBehaviour
{
    //LLM 100%

    [Header("Glow Settings")]
    [SerializeField] private Color m_glowColor = Color.cyan;
    [SerializeField] private float m_minIntensity = 0f;
    [SerializeField] private float m_maxIntensity = 3f;
    [SerializeField] private float m_speed = 2f;

    private Material m_material;

    private void Start()
    {
        m_material = GetComponent<Renderer>().material;
        m_material.EnableKeyword("_EMISSION");
    }

    private void Update()
    {
        float intensity = Mathf.Lerp(
            m_minIntensity,
            m_maxIntensity,
            (Mathf.Sin(Time.time * m_speed) + 1f) / 2f
        );

        m_material.SetColor("_EmissionColor", m_glowColor * intensity);
    }
}