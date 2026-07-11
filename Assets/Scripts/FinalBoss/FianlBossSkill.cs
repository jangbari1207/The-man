using System.Collections;
using UnityEngine;

public class FianlBossSkill : MonoBehaviour
{
    [SerializeField] private GameObject skill1;
    [SerializeField] private GameObject skill2;
    [SerializeField] private Transform[] skill1Pos;
    [SerializeField]private Transform[] skill2Pos;
    [SerializeField] private GameObject Warning;
    [SerializeField] private Transform[] skill3Pos;
    [SerializeField] private GameObject skill31;
    [SerializeField]private GameObject skill32;
    [SerializeField] private GameObject WarningSkill3;
    private void Start()
    {
        StartCoroutine(Skill1());
        StartCoroutine(Skill2());
        StartCoroutine(Skill3());
    }
    private IEnumerator Skill1()
    {
        while (true)
        {
            yield return new WaitForSeconds(15f);

           
            for (int cycle = 0; cycle < 2; cycle++)
            {
                for (int i = 0; i < 8; i++)
                {
                    if (SoundManager.Instance != null)
                    {
                        SoundManager.Instance.PlaySfx(SoundManager.SfxType.FinalSkill1Spawn);
                    }
                    Instantiate(skill1, skill1Pos[i]);
                   
                    if (cycle == 1 && i == 7) continue;

                    yield return new WaitForSeconds(1f);
                }
            }
        }
    }
    private IEnumerator Skill2()
    {
        while (true)
        {
            yield return new WaitForSeconds(20f);

            for (int i = 0; i < skill2Pos.Length; i++) 
            {
                Instantiate(Warning, skill2Pos[i]);
            }

            yield return new WaitForSeconds(1f);

            for (int i = 0; i < skill2Pos.Length; i++)
            {
                Instantiate(skill2, skill2Pos[i]);
            }
        }
    }
    private IEnumerator Skill3()
    {
        while(true)
        {
            yield return new WaitForSeconds(30f);
            
                Instantiate(WarningSkill3, skill3Pos[0]);
                yield return new WaitForSeconds(1f);
                Instantiate(skill31, skill3Pos[0]);
                yield return new WaitForSeconds(1f);

            Instantiate(WarningSkill3, skill3Pos[1]);
            yield return new WaitForSeconds(1f);
            Instantiate(skill32, skill3Pos[1]);
           

        }
    }

}
