using System.Collections;
using UnityEngine;

using TMPro;

public class ChestOpen : MonoBehaviour
{
    private Animator ani;

    [Header("기존 스킬 획득 패널")]
    [SerializeField] private GameObject Skillpanel;

    [Header("새로 추가된 보스 능력 및 교체 팝업")]
    [SerializeField] private string rewardSkillName = "Fireball"; 
    [SerializeField] private GameObject swapChoicePanel;          
    [SerializeField] private TextMeshProUGUI swapText;            

    private PlayerSkillCaster playerSkill;
    private bool isOpened = false; 

    private void Awake()
    {
        ani = GetComponent<Animator>(); 
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isOpened) return;

        if (collision.CompareTag("Player"))
        {
            playerSkill = collision.GetComponent<PlayerSkillCaster>();
            if (playerSkill == null) return;

            isOpened = true;
            ani.SetTrigger("Open");
            if (SoundManager.Instance != null)
            {
                SoundManager.Instance.PlaySfx(SoundManager.SfxType.OpenSFX);
            }
            CheckPlayerSkillStatus();
        }
    }
    public void PlayAttackSound()
    {
        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.PlaySfx(SoundManager.SfxType.OpenChest);
        }
    }
    private void CheckPlayerSkillStatus()
    {
        
        if (playerSkill.ownedSkills.Contains(rewardSkillName))
        {
            isOpened = false;
            return;
        }

       
        if (playerSkill.ownedSkills.Count < 2)
        {
            playerSkill.ChangeSkill(rewardSkillName);
            StartCoroutine(SkillPanel());
        }
  
        else
        {
            if (swapChoicePanel != null)
            {
                swapChoicePanel.SetActive(true);
                if (swapText != null)
                {
                    swapText.text = $"현재 능력 [{playerSkill.currentSkillName}]을 버리고\n[{rewardSkillName}] 능력으로 바꾸시겠습니까?";
                }
            }
        }
    }

    public void OnClickSwapYes()
    {
        rewardSkillName = playerSkill.ChangeSkill(rewardSkillName);
        swapChoicePanel.SetActive(false);
        StartCoroutine(SkillPanel());
    }

    public void OnClickSwapNo()
    {
        swapChoicePanel.SetActive(false);
        isOpened = false;
    }

    private IEnumerator SkillPanel()
    {
        Skillpanel.SetActive(true);
        yield return new WaitForSeconds(2f);
        Skillpanel.SetActive(false);
    }
}