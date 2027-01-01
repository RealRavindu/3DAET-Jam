using UnityEngine;
using System.Collections.Generic;
public class AvalancheDetector : MonoBehaviour
{
    [SerializeField] List<Rigidbody2D> Rocks = new List<Rigidbody2D>();
    [SerializeField] Transform rockSpawnPos;
    bool alreadyActivated = false;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.layer == LayerMask.NameToLayer("Player") && !alreadyActivated)
        {
            alreadyActivated = true;
            ActivateAvalaunche();
        }
    }
    private void ActivateAvalaunche()
    {
        int count = 0;
        foreach(var rock in Rocks)
        {
            rock.transform.position = rockSpawnPos.position + (Vector3.up * count);
            count++;
            rock.bodyType = RigidbodyType2D.Dynamic;
        }
    }
}
