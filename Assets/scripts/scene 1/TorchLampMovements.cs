using UnityEngine;

public class TorchLampMovements : MonoBehaviour
{
    float angle = 0f;
    [SerializeField] private float speed = 1f;
    bool rotateDirection = true;
    void Start()
    {
        
    }

    // Update is called once per frame
    
void Update()
{
    if (rotateDirection)
    {
        angle += speed * Time.deltaTime;

        if (angle >= 45f)
            rotateDirection = false;
    }
    else
    {
        angle -= speed * Time.deltaTime;

        if (angle <= -45f)
            rotateDirection = true;
    }

    transform.localRotation = Quaternion.Euler(0, angle, 0);
}
}
