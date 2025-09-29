using System.Collections.Generic;  // List 사용 시 필요
using UnityEngine;

public class TriggerProjectile : MonoBehaviour
{
    [SerializeField] List<GameObject> projectiles; // 여러 발사체 저장

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            foreach (GameObject proj in projectiles)
            {
                proj.SetActive(true);
                Destroy(gameObject);
            }
        }
    }
}