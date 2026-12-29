using UnityEngine;

public class CameraController : MonoBehaviour
{
    [SerializeField] Transform playerTransform;
    [SerializeField] float followSpeed;
    private void Update()
    {
        Vector3 destination = playerTransform.position;
        destination.z = -10;
        transform.position = Vector3.MoveTowards(transform.position, destination, followSpeed * Time.deltaTime);
    }
}
