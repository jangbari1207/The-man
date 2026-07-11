using UnityEngine;
using System.Collections;
using Unity.Cinemachine; 

public class BossAppear : MonoBehaviour
{
    [SerializeField] private CinemachineCamera playerCam;
    [SerializeField] private CinemachineCamera bossCam;
    public static BossAppear Instance;
    private void Awake()
    {
        Instance = this;
    }
    public void TriggerBossCutscene()
    {
        StartCoroutine(CutsceneRoutine());
    }

    private IEnumerator CutsceneRoutine()
    {
        bossCam.Priority = 15;

        yield return new WaitForSeconds(4f);

        bossCam.Priority = 5;
    }
}