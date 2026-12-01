using UnityEngine;
using UnityEngine.InputSystem;

public class MouseAndCursor_Manager : MonoBehaviour
{
    public bool m_cursorCanChange = true;

    public Texture2D m_idleCursor;
    private Vector2 m_idleCursorPos;
    
    public Texture2D m_investigateCursor;
    private Vector2 m_investigateCursorPos;
    
    public Texture2D m_attackCursor;
    private Vector2 m_attackCursorPos;
    
    public Texture2D m_cantTouchCursor;
    private Vector2 m_cantTouchCursorPos;

    void Start()
    {
        m_idleCursorPos = new Vector2(8, 21);
        m_investigateCursorPos = new Vector2(8, 21);
        m_attackCursorPos = new Vector2(20, 20);
        m_cantTouchCursorPos = new Vector2(250, 250);


        Cursor.SetCursor(m_idleCursor, m_idleCursorPos, CursorMode.Auto);
    }
    void Update()
    {
        if (m_cursorCanChange)
        {
            Ray rayFromCamera = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
            RaycastHit hit;
            if (Physics.Raycast(rayFromCamera, out hit, 100f))
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Ground"))
                {
                    Cursor.SetCursor(m_idleCursor, m_idleCursorPos, CursorMode.Auto);

                }

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Interactable"))
                {
                    Cursor.SetCursor(m_investigateCursor, m_investigateCursorPos, CursorMode.Auto);

                }

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Destructible"))
                {
                    Cursor.SetCursor(m_attackCursor, m_attackCursorPos, CursorMode.Auto);

                }

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Enemy"))
                {
                    Cursor.SetCursor(m_attackCursor, m_attackCursorPos, CursorMode.Auto);
                }

                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Default"))
                {
                    Cursor.SetCursor(m_idleCursor, m_idleCursorPos, CursorMode.Auto);
                }
            }
        }
        

    }

    public void DisableCursor()
    {
        Cursor.SetCursor(m_cantTouchCursor, m_cantTouchCursorPos, CursorMode.Auto);
        SetCursorAvailable(false);
    }

    public void EnableCursor()
    {
        Cursor.SetCursor(m_idleCursor, m_idleCursorPos, CursorMode.Auto);
        SetCursorAvailable(true);
    }


    void ChangeCursorTo(Texture2D MyCursor)
    {
        if(MyCursor = m_cantTouchCursor)
        {
            Cursor.SetCursor(MyCursor, m_cantTouchCursorPos, CursorMode.Auto);
        }
    }

    void SetCursorAvailable(bool CursorAvailable)
    {
        m_cursorCanChange = CursorAvailable;
    }


}