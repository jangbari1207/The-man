using System.Collections;
using UnityEngine;

public class FinalBossAppear : MonoBehaviour
{
    private Rigidbody2D rb;
    private float speed = 3f;
    private Vector2 targetPosition = new Vector2(129.38f, -7.9f);
    public static FinalBossAppear instance;
    private SpriteRenderer sr;
    [SerializeField] private GameObject Hppanel;
   
    private void Awake()
    {
        instance=this;
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }
    private void Start()
    {
        StartCoroutine(Appear());
    }
    public IEnumerator Appear()
    {
        yield return new WaitForSeconds(2.5f);

        if (sr != null) sr.enabled = true;
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalAppear);
        }
        while (Vector2.Distance(transform.position, targetPosition) > 0.05f)
        {
            transform.position = Vector2.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);

            yield return null;
        }

        transform.position = targetPosition;

       
        Hppanel.SetActive(true);
    }
}
