using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSkill : MonoBehaviour
{
    [SerializeField] private Transform[] SkillPos;
    [SerializeField] private Transform BossSkillposition;
    [SerializeField] private GameObject FireballPrefab;

    public static BossSkill instance;

    public Stack<GameObject> firePool = new Stack<GameObject>();
    private List<GameObject> allFires = new List<GameObject>();

    private int fireCount = 12;
    public bool isSkill = false;

    private Animator ani;
    private Coroutine skillCoroutine;

    private void Awake()
    {
        ani = GetComponent<Animator>();
        instance = this;

        for (int i = 0; i < fireCount; i++)
        {
            Create();
        }
    }

    private void Create()
    {
        GameObject fire = Instantiate(FireballPrefab);
        fire.SetActive(false);

        firePool.Push(fire);
        allFires.Add(fire);
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(15f);

            ani.SetFloat("Move", 0);
            transform.position = BossSkillposition.position;
            isSkill = true;

            foreach (Transform pos in SkillPos)
            {
                if (firePool.Count <= 0)
                {
                    isSkill = false;
                    yield break;
                }

                GameObject fire = firePool.Pop();
                fire.transform.position = pos.position;
                fire.SetActive(true);

                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss1SkillSpawn);
                }

                yield return new WaitForSeconds(0.5f);
            }

            isSkill = false;
        }
    }

    public void StartSkill()
    {
        if (skillCoroutine != null)
            return;

        skillCoroutine = StartCoroutine(Spawn());
    }

    public void ResetSkill()
    {
        if (skillCoroutine != null)
        {
            StopCoroutine(skillCoroutine);
            skillCoroutine = null;
        }

        StopAllCoroutines();

        isSkill = false;

        firePool.Clear();

        foreach (GameObject fire in allFires)
        {
            fire.SetActive(false);
            firePool.Push(fire);
        }
    }
}