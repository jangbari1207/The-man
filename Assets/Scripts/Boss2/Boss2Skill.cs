using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boss2Skill : MonoBehaviour
{
    [SerializeField] private Transform[] SkillPos;
    [SerializeField] private GameObject elecballPrefab;

    public static Boss2Skill instance;

    public Stack<GameObject> elecPool = new Stack<GameObject>();
    private List<GameObject> allElecs = new List<GameObject>();

    private int elecCount = 16;
    public bool isSkill = false;

    private Animator ani;
    private Coroutine skillCoroutine;

    private void Awake()
    {
        ani = GetComponent<Animator>();
        instance = this;

        for (int i = 0; i < elecCount; i++)
        {
            Create();
        }
    }

    private void Create()
    {
        GameObject elec = Instantiate(elecballPrefab);
        elec.SetActive(false);

        elecPool.Push(elec);
        allElecs.Add(elec);
    }

    private IEnumerator Spawn()
    {
        while (true)
        {
            yield return new WaitForSeconds(15f);

            isSkill = true;

            ShuffleSkillPositions();

            foreach (Transform pos in SkillPos)
            {
                if (elecPool.Count <= 0)
                {
                    isSkill = false;
                    yield break;
                }

                GameObject elec = elecPool.Pop();
                elec.transform.position = pos.position;
                elec.SetActive(true);

                if (SoundManager.Instance != null)
                {
                    SoundManager.Instance.PlaySfx(SoundManager.SfxType.Boss2Thunder);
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

        elecPool.Clear();

        foreach (GameObject elec in allElecs)
        {
            elec.SetActive(false);
            elecPool.Push(elec);
        }
    }

    private void ShuffleSkillPositions()
    {
        for (int i = 0; i < SkillPos.Length; i++)
        {
            int randomIndex = Random.Range(i, SkillPos.Length);

            Transform temp = SkillPos[i];
            SkillPos[i] = SkillPos[randomIndex];
            SkillPos[randomIndex] = temp;
        }
    }
}