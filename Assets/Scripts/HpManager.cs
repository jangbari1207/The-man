using UnityEngine;

public class HpManager : MonoBehaviour
{
    private static HpManager _instance;

    public static HpManager Instance
    {
        get
        {
            if (_instance == null)
            {
                _instance = FindFirstObjectByType<HpManager>();
            }

            return _instance;
        }
    }

    // -1이면 새 게임으로 판단
    public int PlayerCurrentHealth { get; set; } = -1;

    private void Awake()
    {
        if (_instance != null && _instance != this)
        {
            Destroy(gameObject);
            return;
        }

        _instance = this;

        transform.SetParent(null);
        DontDestroyOnLoad(gameObject);
    }
}