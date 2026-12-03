using System;
using TMPro;
using UnityEngine;

public class Interface_PointsMinus : MonoBehaviour
{
    [Header("TMP")]
    [SerializeField] private TextMeshPro m_text;
    [SerializeField] private float m_endPositionInterval = 0.2f;
    private float m_timer;
    private bool m_textIsMoving = false;
    private Vector3 m_startPositionText;
    private Vector3 m_endPositionText;
    private Color m_color;
    private void Start()
    {
        m_startPositionText = m_text.transform.localPosition;
        m_color = m_text.color;
    }
    private void Update()
    {
        if (m_textIsMoving)
        {
            m_timer += Time.deltaTime;

            float progress = m_timer / 1f;

            m_text.transform.localPosition = Vector3.Lerp(m_text.transform.localPosition, m_endPositionText, progress);//Hardcoder volontairement

            Color color = m_text.color;
            color.a = Mathf.Lerp(color.a, 0f, Time.deltaTime * 5f);//Idem ici
            m_text.color = color;

            if (color.a < 0.01f)
            {
                color.a = 0f;
                m_text.color = color;
            }
            if (progress >= 1f)
            {
                color.a = 1f;
                m_text.color = color;
                m_text.transform.localPosition = m_startPositionText;

                m_textIsMoving = false;
                m_text.gameObject.SetActive(false);

            }
        }

    }

    public void TextLogic(int damage)
    {
        m_timer = 0f;

        m_text.gameObject.SetActive(true);

        m_text.text = "-" + damage.ToString();

        m_text.color = m_color;
        m_text.transform.localPosition = m_startPositionText;
        m_endPositionText = m_startPositionText + new Vector3(0, m_endPositionInterval, 0);

        m_textIsMoving = true;

        


    }
}
