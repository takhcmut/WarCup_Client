using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;

public class SceneLoader : MonoBehaviour
{
    [SerializeField] private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
    }
    private void OnEnable()
    {
        SceneEventManager.OnLoadSceneRequested += LoadSceneByName;
    }

    private void OnDisable()
    {
        SceneEventManager.OnLoadSceneRequested -= LoadSceneByName;
    }
    private void LoadSceneByName(string name)
    {
        StartCoroutine(SceneLoad(name));
    }
    private IEnumerator SceneLoad(string value)
    {
        animator.SetTrigger("Start");
        AsyncOperation operation = SceneManager.LoadSceneAsync(value);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / 0.9f);


            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(1f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
public static class SceneEventManager
{
    public static event Action<string> OnLoadSceneRequested;

    public static void RequestSceneLoad(string sceneName)
    {
        OnLoadSceneRequested?.Invoke(sceneName);
    }
}

