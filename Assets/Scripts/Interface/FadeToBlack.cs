
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class FadeToBlack : MonoBehaviour
{
    private Image m_image;
    [SerializeField] float m_fadeSpeed = 1f;

    private bool m_fadeIn;
    private bool m_fadeOut;


    [SerializeField] private UnityEvent m_onFadeInFinished;
    [SerializeField] private UnityEvent m_onFadeOutFinished;

    //---------------DEBUG----------------|
    [ContextMenu("Debug / Fade In")]//----|
    private void DebugFadeIn()//----------|
    {//-----------------------------------|
        FadeIn();//-----------------------|
    }//-----------------------------------|
    [ContextMenu("Debug / Fade Out")]//---|
    private void DebugFadeOut()//---------|
    {//-----------------------------------|
        FadeOut();//----------------------|
    }//-----------------------------------|
    //---------------DEBUG----------------|
    private void Start()
    {
        m_image = GetComponent<Image>();
    }
    void Update()
    {
        Color color = m_image.color;

        if (m_fadeIn)
        {
            color.a += m_fadeSpeed * Time.deltaTime;

            if (color.a >= 1f)
            {
                color.a = 1f;
                m_fadeIn = false;

                m_onFadeInFinished?.Invoke();
            }
        }

        if (m_fadeOut)
        {
            color.a -= m_fadeSpeed * Time.deltaTime;

            if (color.a <= 0f)
            {
                color.a = 0f;
                m_fadeOut = false;
                m_onFadeOutFinished?.Invoke();

            }
        }

        m_image.color = color;
    }

    public void FadeIn()
    {
        m_fadeOut = false;
        m_fadeIn = true;
    }

    public void FadeOut()// l ecran devient noir
    {
        m_fadeIn = false;
        m_fadeOut = true;
    }
}