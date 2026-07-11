using UnityEngine;

public class Portal : MonoBehaviour
{
    private float delay = 3f;
    [SerializeField] private string SceneName;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            GetComponent<Collider2D>().enabled = false;

            UIManager.Instance.ChangeSceneWithLoading(SceneName, delay);
        }
    }
}