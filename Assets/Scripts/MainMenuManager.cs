using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuManager : MonoBehaviour
{
    private void Start()
    {
        Cursor.visible = true;
    }
    public void ClickedPlay()
    {
        SceneManager.LoadScene("Joint Test");
    }
}
