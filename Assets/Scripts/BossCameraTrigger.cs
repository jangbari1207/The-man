using UnityEngine;
using Unity.Cinemachine; 

public class BossCameraPriorityCtrl : MonoBehaviour
{
    [SerializeField] private CinemachineCamera normalCamera; 
    [SerializeField] private CinemachineCamera bossCamera;   

    private void Start()
    {
      
        if (normalCamera != null) normalCamera.Priority = 10;
        if (bossCamera != null) bossCamera.Priority = 5; 
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
    
        if (other.CompareTag("Player"))
        {
           
            if (bossCamera != null) bossCamera.Priority = 20; 
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
       
        if (other.CompareTag("Player"))
        {
           
            if (bossCamera != null) bossCamera.Priority = 5;  
        }
    }
}