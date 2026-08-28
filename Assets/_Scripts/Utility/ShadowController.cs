using System.Collections;
using UnityEngine;

public class ShadowController : MonoBehaviour
{
    [SerializeField] private float duration = 1f;

    private void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();

        foreach (Renderer rend in renderers)
        {
            if (rend.material != null)
            {
                StartCoroutine(FadeOut(rend.material));
            }
        }
        Destroy(gameObject, duration);
    }

    IEnumerator FadeOut(Material mat)
    {
        float time = 0;
        Color color = mat.GetColor("_Color");

        while (time < duration)
        {
            float t = time / duration;
            color.a = 1 - t;
            mat.SetColor("_Color", color);

            time += Time.deltaTime;
            yield return null;
        }

        color.a = 0;
        mat.SetColor("_Color", color);
    }
}