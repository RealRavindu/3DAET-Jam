using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class RollyPolly : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float rotateSpeed, jumpSpeed, fallSpeed, rollSpeed;
    [SerializeField] SplineContainer path;
    [SerializeField] AnimationCurve jumpSpeedDecelCurve;
    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    [ContextMenu("Jump")]
    private void Jump()
    {
        StartCoroutine(RollAwayRoutine());
    }
    private IEnumerator RollAwayRoutine()
    {
        float progress = 0;
        while (progress < 1)
        {
            progress += jumpSpeed * Time.deltaTime;
            transform.position = path.EvaluatePosition(0, progress);
            yield return null;
        }
        progress = 0;
        while (progress < 1)
        {
            progress += fallSpeed * Time.deltaTime;
            transform.position = path.EvaluatePosition(1, progress);
            yield return null;
        }
        progress = 0;
        while (progress < 1)
        {
            progress += rollSpeed * Time.deltaTime;
            transform.position = path.EvaluatePosition(2, progress);
            yield return null;
        }
    }
}
