using UnityEngine;
using UnityEngine.InputSystem;

public class StickEnd : MonoBehaviour
{
    private TargetJoint2D targetJoint;
    [SerializeField] float maxRadius;
    [SerializeField] Transform playerTransform;
    private void Start()
    {
        targetJoint = GetComponent<TargetJoint2D>();
    }
    void FixedUpdate()
    {
        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector2 direction = mousePos - playerTransform.position;

        float minRadius = Vector2.Distance(playerTransform.position, transform.position);

        if (direction.magnitude < minRadius)
        {
            direction = (Vector2)transform.position - (Vector2)playerTransform.position;
        }
        else
        {
            direction = Vector2.ClampMagnitude(direction, maxRadius);
        }

        targetJoint.target = (Vector2)playerTransform.position + direction;
    }
}