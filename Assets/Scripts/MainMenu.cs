using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class MainMenu : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject settingsPanel;
    public GameObject loadingPanel;

    [Header("Audio Settings")]
    public AudioMixer audioMixer;
    public Slider volumeSlider;
    public AudioSource audioSource;
    public AudioClip clickSound;

    public static MainMenu instance;
    private void Awake()
    {
        instance = this;
    }
    private void Start()
    {
        
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", -20f);

       
        volumeSlider.value = savedVolume;

        
        SetVolume(savedVolume);

       
        volumeSlider.onValueChanged.AddListener(SetVolume);

        
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(false);
        }
    }
    public void QuitGame()
    {
        PlaySound();

#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
    Application.Quit();
#endif
    }
    public void GoToMainMenu()
    {
        PlaySound();

        // 저장된 플레이어 체력 초기화
        if (HpManager.Instance != null)
        {
            HpManager.Instance.PlayerCurrentHealth = -1;
        }

        StartCoroutine(LoadSceneWithDelay("MainStart", 1.0f));
    }
    public void StartButton()
    {
        PlaySound();

        // 새 게임 시작
        if (HpManager.Instance != null)
        {
            HpManager.Instance.PlayerCurrentHealth = -1;
        }

        StartCoroutine(LoadSceneWithDelay("Tutorial", 2.0f));
    }

    public void OpenSettings()
    {
        PlaySound();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    public void CloseSettings()
    {
        PlaySound();

        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    public void SetVolume(float volume)
    {
        
        if (volume <= -40f)
        {
            audioMixer.SetFloat("MasterVolume", -80f);
        }
        else
        {
            audioMixer.SetFloat("MasterVolume", volume);
        }

        
        PlayerPrefs.SetFloat("MasterVolume", volume);
        PlayerPrefs.Save();
    }

    private void PlaySound()
    {
        if (audioSource != null && clickSound != null)
        {
            audioSource.PlayOneShot(clickSound);
        }
    }

    public IEnumerator LoadSceneWithDelay(string sceneName, float delay)
    {
        if (loadingPanel != null)
        {
            loadingPanel.SetActive(true);
        }

        yield return new WaitForSeconds(delay);

        SceneManager.LoadScene(sceneName);
    }
}