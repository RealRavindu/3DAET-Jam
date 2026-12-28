using UnityEngine;
using UnityEngine.InputSystem;

public class StickController : MonoBehaviour
{
    Rigidbody2D m_rb;
    HingeJoint2D m_joint;
    JointMotor2D m_jm;


    public float SWING_FORCE = 1.0f;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_joint = GetComponentInParent<HingeJoint2D>();
        m_rb = GetComponent<Rigidbody2D>();
        
    }

    // Update is called once per frame
    void Update()
    {         
    
    }
}
