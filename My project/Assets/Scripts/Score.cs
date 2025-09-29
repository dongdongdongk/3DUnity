using UnityEngine;

public class Score : MonoBehaviour
{
    int hits = 0;

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag != "Hit")
        {
            hits++;
            Debug.Log("당신은" + hits + "번 충돌하였습니다.");
        }
    }
}
