using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;
using System;
using System.Threading.Tasks;

public class SceneLoader : MonoBehaviour
{
    private Animator _animator;
    private void Awake()
    {
        _animator = GetComponent<Animator>();

        if (GlobalAudioManager.Instance != null && 
            GlobalAudioManager.Instance.CurrentMusicState == BackgroundMusicState.None)
        {
            GlobalAudioManager.Instance.PlayMusic(BackgroundMusicState.MainMenu);
        }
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
        _animator.SetTrigger("Start");
        
        AsyncOperation operation = SceneManager.LoadSceneAsync(value);
        operation.allowSceneActivation = false;

        while (!operation.isDone)
        {
            if (operation.progress >= 0.9f)
            {
                yield return new WaitForSeconds(2f);
                operation.allowSceneActivation = true;
            }

            yield return null;
        }
    }
}
public static class SceneEventManager
{
    public static event Action<string> OnLoadSceneRequested;

    public static Task RequestSceneLoad(string sceneName)
    {
        OnLoadSceneRequested?.Invoke(sceneName);
        
        var tcs = new TaskCompletionSource<bool>();
        
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneName);
        
        asyncLoad.completed += (operation) =>
        {
            tcs.SetResult(true);
        };
        
        return tcs.Task;
    }
}

