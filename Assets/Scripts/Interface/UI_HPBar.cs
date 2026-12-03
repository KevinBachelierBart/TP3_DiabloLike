using UnityEngine;
using UnityEngine.UI;

public class UI_HPBar : MonoBehaviour
{
    private Image m_image;
    private float m_fillAmount;
    void Start()
    {
        m_image = GetComponent<Image>();
        m_fillAmount = m_image.fillAmount;
    }

    public void TakeDamage(int damage)
    {
        float realDamage = damage / 10;
    }
}
