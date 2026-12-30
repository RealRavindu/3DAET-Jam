using System.Collections;
using UnityEngine;
using UnityEngine.Splines;

public class RollyPolly : MonoBehaviour
{
    Rigidbody2D rb;
    [SerializeField] float rotateSpeed, moveSpeed;
    [SerializeField] SplineContainer path;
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
        while (true)
        {
            progress += Time.deltaTime;
            progress %= 1f;
            transform.position = path.EvaluatePosition(progress);
            yield return null;
        }
    }
}
