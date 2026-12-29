using UnityEngine;
using UnityEngine.InputSystem;

public class MouseController : MonoBehaviour
{
    //MOUSE WILL HAVE RIGIDBODY2D AND A SPRING JOINT TO CONSTANTLY PULL ON THE SWORD

    SpringJoint2D m_joint;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_joint = GetComponent<SpringJoint2D>();
    }

    // Update is called once per frame
    void Update()
    {

        var temp = Mouse.current.position.ReadValue();
        transform.position = Camera.main.ScreenToWorldPoint(new Vector3(temp.x, temp.y, 0));
        Debug.Log("Ball Position: " + transform.position);
        Debug.Log("Mouse Pos: " + temp);


    }
}
