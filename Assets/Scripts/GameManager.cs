using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    public PlayerController player;
    [SerializeField] Transform rollyPollyTransform;
    [SerializeField] Vector3 rollyPollyStartPos;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
            return;
        }
        Instance = this;
        Cursor.visible = false;
    }
    private void Start()
    {
        rollyPollyTransform.position = rollyPollyStartPos;
    }
}
