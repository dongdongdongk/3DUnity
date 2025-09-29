using UnityEngine;

public class Oscillator : MonoBehaviour
{
    [SerializeField] Vector3 movementVector;
    [SerializeField] float speed;
    Vector3 startPosiotion;
    Vector3 endPosition;
    float movementFactor;

    void Start()
    {
        startPosiotion = transform.position;
        endPosition = startPosiotion + movementVector;
    }

    void Update()
    {
        movementFactor = Mathf.PingPong(Time.time * speed, 1f);
        transform.position = Vector3.Lerp(startPosiotion, endPosition, movementFactor);
    }
}
