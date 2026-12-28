using UnityEngine;

public class GroundChecker : MonoBehaviour
{

    BoxCollider2D m_col;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_col = GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!GameManager.Instance.player.GetJump())
        {
            GameManager.Instance.player.SetJump(true);
        }
    }
}
