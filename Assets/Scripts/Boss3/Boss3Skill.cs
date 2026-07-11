using System.Collections;
using UnityEngine;

public class Boss3Skill : MonoBehaviour
{
    [SerializeField] private Transform[] TelPos;
    private Animator ani;
    public bool isSkill = false;
    public static Boss3Skill instance;

    [Header("Shield Settings")]
    [SerializeField] private float shieldDuration = 5f;   
    [SerializeField] private float shieldCooldown = 15f;  
    public bool isDefending { get; private set; } = false; 
    private void Awake()
    {
        instance = this;
        ani = GetComponent<Animator>();
    }
    public void StartSkill()
    {
        StartCoroutine(StartTel());    
        StartCoroutine(StartDefend()); 
    }
    public IEnumerator StartTel()
    {
        while (true)
        {
            yield return new WaitForSeconds(20f);

            isSkill = true;
            if (ani != null)
            {
                ani.SetFloat("Speed", 0);
                ani.SetTrigger("Tel1");
            }
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaTel);
            }
            yield return new WaitForSeconds(1.333f);

            if (TelPos != null && TelPos.Length > 0)
            {
                transform.position = TelPos[Random.Range(0, TelPos.Length)].position;
            }
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaTel2);
            }
            if (ani != null)
            {
                ani.SetTrigger("Tel2");
            }

            yield return new WaitForSeconds(1.167f);

            isSkill = false;
        }
    }
    private IEnumerator StartDefend()
    {
        

        while (true)
        {
            yield return new WaitForSeconds(shieldCooldown);

            isDefending = true;
            
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.NinjaDefend);
            }
            if (ani != null)
            {
                ani.SetFloat("Speed", 0);
              
                ani.SetBool("IsShielding", true);
                ani.SetTrigger("Defend");
            }

            yield return new WaitForSeconds(shieldDuration);

            isDefending = false;
            

            if (ani != null)
            {
                ani.SetBool("IsShielding", false);
            }
        }
    }
}
