using UnityEngine;

public class ArmPivot : MonoBehaviour
{
    [SerializeField] Transform playerTransform, crosshairTransform;
    private void Update()
    {
        Vector2 direction = crosshairTransform.position - playerTransform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

        transform.rotation = Quaternion.Euler(0, 0, angle);

    }
}