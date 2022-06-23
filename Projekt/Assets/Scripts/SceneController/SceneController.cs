using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
/// <summary>
/// @Author Philipp Borucki
/// </summary>
public class SceneController : MonoBehaviour
{
    // Singleton
    private static SceneController _instance;
    public static SceneController Instance
    {
        get
        {
            if (_instance == null)
            {
                var gameObject = new GameObject();
                gameObject.AddComponent<SceneController>();
            }
            return _instance;
        }
    }

    private SceneDatabase sceneDatabase;
    
    private Scene _currentScene;
    
    private void Awake()
    {
        if (_instance)
        {
            Destroy(gameObject);
        }
        else
        {
            _instance = this;
            _instance.sceneDatabase = Resources.Load<SceneDatabase>("SceneDatabase");
        }
    }

    private void Start()
    {
        _currentScene = SceneManager.GetActiveScene();
    }

    public Scene GetSceneInformation()
    {
        return _currentScene;
    }

    public IEnumerable<SceneData> GetLevels()
    {
        // Removes first and last element with O(n)
        return sceneDatabase.GetSceneDatas().Skip(1).Reverse().Skip(1).Reverse();
    }

    #region Scene control
    public void ReloadScene()
    {
        LoadScene(_currentScene.buildIndex, LoadSceneMode.Single);
    }

    public void NextScene()
    {
        LoadScene(sceneDatabase.GetNextSceneData(_currentScene.buildIndex).sceneBuildIndex, LoadSceneMode.Single);
    }

    #endregion

    #region Music clips

    public List<AudioClip> GetBackgroundMusic()
    {
        return sceneDatabase.GetSceneDataFromBuildIndex(_currentScene.buildIndex).backgroundMusic;
    }
    
    public List<AudioClip> GetBattleMusic()
    {
        return sceneDatabase.GetSceneDataFromBuildIndex(_currentScene.buildIndex).battleMusic;
    }

    #endregion

    #region Load Scene

    public void LoadScene(string sceneIdentifier, LoadSceneMode loadSceneMode)
    {
        StartCoroutine(LoadSceneAsync(sceneIdentifier, loadSceneMode));
    }
    
    public void LoadScene(int sceneIdentifier, LoadSceneMode loadSceneMode)
    {
        StartCoroutine(LoadSceneAsync(sceneIdentifier, loadSceneMode));
    }
    
    public void LoadScene(string sceneIdentifier, LoadSceneParameters loadSceneParameters)
    {
        StartCoroutine(LoadSceneAsync(sceneIdentifier, loadSceneParameters));
    }
    
    public void LoadScene(int sceneIdentifier, LoadSceneParameters loadSceneParameters)
    {
        StartCoroutine(LoadSceneAsync(sceneIdentifier, loadSceneParameters));
    }

    #endregion

    #region Coroutines for level Load

    private IEnumerator LoadSceneAsync(string sceneIdentifier, LoadSceneMode loadSceneMode)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIdentifier, loadSceneMode);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        _currentScene = SceneManager.GetActiveScene();
    }
    
    private IEnumerator LoadSceneAsync(int sceneIdentifier, LoadSceneMode loadSceneMode)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIdentifier, loadSceneMode);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        _currentScene = SceneManager.GetActiveScene();
    }
    
    private IEnumerator LoadSceneAsync(string sceneIdentifier, LoadSceneParameters loadSceneParameters)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIdentifier, loadSceneParameters);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        _currentScene = SceneManager.GetActiveScene();
    }
    
    private IEnumerator LoadSceneAsync(int sceneIdentifier, LoadSceneParameters loadSceneParameters)
    {
        AsyncOperation asyncLoad = SceneManager.LoadSceneAsync(sceneIdentifier, loadSceneParameters);
        
        while (!asyncLoad.isDone)
        {
            yield return null;
        }
        
        _currentScene = SceneManager.GetActiveScene();
    }

    #endregion
}
