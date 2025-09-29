using UnityEngine;

public class RockTrigger : MonoBehaviour
{
    [SerializeField] private GameObject trapRock;
    
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (trapRock != null)
            {
                trapRock.SetActive(true);
            }
        }
    }
}