using UnityEngine;

public class BossTalk : MonoBehaviour
{
    [SerializeField] private GameObject bossHppanel;
    [SerializeField] private GameObject bossHppanel2;
    [SerializeField]private GameObject bossHppanel3;
    public string npcName;
    [TextArea(3, 10)]
    public string[] dialogueLines;

    private bool hasTalked = false;
    private bool isDialogueFinishedPermanent = false;

    private BossSkill _bossSkill;
    private Boss2Skill _bossSkill2;
   private Boss3Skill _bossSkill3;
    private void Awake()
    {
        _bossSkill = GetComponentInParent<BossSkill>();
        _bossSkill2 = GetComponentInParent<Boss2Skill>();
        _bossSkill3 =GetComponentInParent<Boss3Skill>();

    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDialogueFinishedPermanent) return;

        if (other.CompareTag("Player") && !hasTalked)
        {
            if (!DialogueManager.Instance.dialoguePanel.activeSelf)
            {
                BossAppear.Instance.TriggerBossCutscene();
                DialogueManager.Instance.StartDialogue(npcName, dialogueLines);
                hasTalked = true;

                if (_bossSkill != null || _bossSkill2 != null ||_bossSkill3 != null)
                {
                    DialogueManager.Instance.OnEndDialog += HandleDialogEnd;//구독
                }
            }
        }
    }
    //구독을 하고 대화가 끝나면 Dialoguemanager에서 OnEndDialog를 보낸다. 그럼 대화가 끝났으니 구독을 취소하고 카운드다운
    //시작
    private void HandleDialogEnd()
    {
        DialogueManager.Instance.OnEndDialog -= HandleDialogEnd;//구독 취소

        if (_bossSkill != null)
        {
            bossHppanel.SetActive(true);
            _bossSkill.StartSkill();
        }
        if (_bossSkill2 != null)
        {
            bossHppanel2.SetActive(true);
            _bossSkill2.StartSkill();
        }
        if(_bossSkill3 != null)
        {
            bossHppanel3.SetActive(true);
            _bossSkill3.StartSkill();
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (hasTalked && !DialogueManager.Instance.dialoguePanel.activeSelf)
            {
                isDialogueFinishedPermanent = true;
            }
            hasTalked = false;
        }
    }
}