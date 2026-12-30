using UnityEngine;

public class Checkpoint : MonoBehaviour
{
    bool activated;
    Transform checkpointVis;
    private void Start()
    {
        checkpointVis = transform.GetChild(0);
    }
    public void ActivateCheckpoint()
    {
        if (activated) return;
        activated = true;
        Settings.checkpointPos = transform.position;
        VisualUpdate();
        SoundManager.Instance.onCheckpointActivated.Invoke();
    }
    public void VisualUpdate()
    {
        //checkpointVis.GetComponent<SpriteRenderer>().color = Color.green;
        checkpointVis.GetComponent<Animator>().SetTrigger("Activate");
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.layer == LayerMask.NameToLayer("Player"))
        {
            ActivateCheckpoint();
        }
    }
}
