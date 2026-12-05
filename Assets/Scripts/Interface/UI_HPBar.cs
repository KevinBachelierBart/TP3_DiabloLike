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

    public void ReduceHPBar(int damage, int TotalHP)
    {
        float realDamage = damage / (float)TotalHP;
        m_image.fillAmount -= realDamage;
    }

    public void IncreaseHPBar(int damage, int TotalHP) 
    {
        float realDamage = damage / (float)TotalHP;
        m_image.fillAmount += realDamage;
    }

}
