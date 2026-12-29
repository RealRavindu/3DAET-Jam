using UnityEngine;

public class StickEnd : MonoBehaviour
{
    [SerializeField] Transform crosshairTransform;
    private void Update()
    {
        Vector2 direction = crosshairTransform.position - transform.position;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        angle -= 90;
        transform.rotation = Quaternion.Euler(0, 0, angle);

    }
}
