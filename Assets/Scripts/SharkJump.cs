using UnityEngine;

public class SharkJump : MonoBehaviour
{
    public float jumpHeight = 2f;
    public float jumpSpeed = 2f;

    Vector3 startPos;
    float timer;

    void Start()
    {
        startPos = transform.position;
    }

    void Update()
    {
        timer += Time.deltaTime * jumpSpeed;

        float y = Mathf.Abs(Mathf.Sin(timer)) * jumpHeight;

        transform.position = new Vector3(startPos.x, startPos.y + y, startPos.z);
    }
}
