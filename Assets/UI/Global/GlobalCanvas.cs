using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class GlobalCanvas : MonoBehaviour
{
    [SerializeField] private Image globalTransition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    public IEnumerator FadeIn(float duration)
    {
        float elapsedTime = 0f;
        Color color = globalTransition.color;

        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;

            color.a = Mathf.Lerp(1f, 0f, elapsedTime / duration);
            globalTransition.color = color;
            yield return null;
        }

        color.a = 0f;
        globalTransition.color = color;
    }

    public IEnumerator FadeOut(float duration)
    {
        float elapsedTime = 0f;
        Color color = globalTransition.color;
        while (elapsedTime < duration)
        {
            elapsedTime += Time.deltaTime;
            color.a = Mathf.Lerp(0f, 1f, elapsedTime / duration);
            globalTransition.color = color;
            yield return null;
        }

        color.a = 1f;
        globalTransition.color = color;
    }
  
}
