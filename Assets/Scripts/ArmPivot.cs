using UnityEngine;
using UnityEngine.InputSystem;

public class ArmPivot : MonoBehaviour
{
    [SerializeField] Vector3 offset;
    [SerializeField] Transform playerTransform;
    public bool isFlipped;
    private void Update()
    {
        Vector2 direction = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue()) - playerTransform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle = isFlipped ? angle + 180 : angle;
        transform.rotation = Quaternion.Euler(0, 0, angle);

    }
}