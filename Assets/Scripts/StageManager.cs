using UnityEngine;

public class StageManager : MonoBehaviour
{
    public static StageManager Instance;

    [SerializeField] private GameObject portal;
    [SerializeField] private Transform enemyRoot;

    private int enemyCount;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        portal.SetActive(false);

        enemyCount = enemyRoot.childCount;
    }

    public void EnemyDead()
    {
        enemyCount--;

       

        if (enemyCount <= 0)
        {
            portal.SetActive(true);
        }
    }
}