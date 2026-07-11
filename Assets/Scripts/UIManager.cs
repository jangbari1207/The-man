using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance { get; private set; }

    [SerializeField] private GameObject loadingPanel;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;

            
            DontDestroyOnLoad(gameObject);

           
            if (loadingPanel != null)
            {
                DontDestroyOnLoad(loadingPanel.transform.root.gameObject);
            }
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }

    public void ChangeSceneWithLoading(string sceneName, float delay)
    {
        StartCoroutine(LoadSceneProcess(sceneName, delay));
    }

    private IEnumerator LoadSceneProcess(string sceneName, float delay)
    {
        if (loadingPanel != null)
        {
            loadingPanel.transform.SetAsLastSibling();
            loadingPanel.SetActive(true);
        }

        yield return new WaitForSeconds(delay);

        SceneManager.LoadScene(sceneName);

        yield return null;

        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
}