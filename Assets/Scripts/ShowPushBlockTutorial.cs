using UnityEngine;

public class ShowPushBlockTutorial : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        TutorialManager.Instance.ShowPushBlockTut();
    }
}
