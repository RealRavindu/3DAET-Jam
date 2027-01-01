using System.Collections;
using UnityEngine;

public class TutorialPrompt : MonoBehaviour
{
    [SerializeField] float fadeTime = 1.6f;
    CanvasGroup CG;
    Coroutine fadeCR;
    private void Start()
    {
        CG = GetComponent<CanvasGroup>();
    }
    public void ShowTutorial()
    {
        if(fadeCR != null)
        {
            StopCoroutine(fadeCR);
        }
        StartCoroutine(ChangeCGAlphaRoutine(1));
    }
    public void FadeTutorial()
    {
        if (fadeCR != null)
        {
            StopCoroutine(fadeCR);
        }
        StartCoroutine(ChangeCGAlphaRoutine(0));
    }
    public IEnumerator ChangeCGAlphaRoutine(float alpha)
    {
        float t = 0;
        float startAlpha = CG.alpha;
        while(t < 1)
        {
            t += fadeTime * Time.deltaTime;
            CG.alpha = Mathf.Lerp(startAlpha, alpha, t);
            yield return null;
        }
        CG.alpha = alpha;
        fadeCR = null;
    }
}
