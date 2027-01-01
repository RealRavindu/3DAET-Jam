using UnityEngine;
using UnityEngine.InputSystem;

public class ArmPivot : MonoBehaviour
{
    [SerializeField] Vector3 offset;
    [SerializeField] Transform playerTransform;
    public bool isFlipped, canMove;
    private Quaternion originalRot;
    private void Start()
    {
        originalRot = transform.rotation;
    }
    private void OnEnable()
    {
        PlayerController.onEnableMovement += HandleEnableMovement;
        PlayerController.onDisableMovement += HandleDisableMovement;
    }
    private void OnDisable()
    {
        PlayerController.onEnableMovement -= HandleEnableMovement;
        PlayerController.onDisableMovement -= HandleDisableMovement;
    }
    private void Update()
    {
        if (!canMove)
        {
            transform.rotation = originalRot;
            return;
        }
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        Plane plane = new Plane(Vector3.forward, playerTransform.position);

        if (plane.Raycast(ray, out float distance))
        {
            Vector3 mouseWorldPosition = ray.GetPoint(distance);
            Vector2 direction = mouseWorldPosition - playerTransform.position;

            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            angle = isFlipped ? angle + 180 : angle;

            transform.rotation = Quaternion.Euler(0, 0, angle);
        }
    }
    private void HandleDisableMovement()
    {
        canMove = false;
    }
    private void HandleEnableMovement()
    {
        canMove = true;
    }

}