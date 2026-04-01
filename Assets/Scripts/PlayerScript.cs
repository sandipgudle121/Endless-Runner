using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public Rigidbody playerRb;
    public float forwardForce = 30.0f;
    public float turnSpeed = 2.0f;
    public float minXLimit = -4.5f;
    public float maxXLimit = 4.5f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 playerPos = transform.position;
        playerPos.x = Mathf.Clamp(playerPos.x, minXLimit, maxXLimit);
        transform.position = playerPos;

        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D))
        {
            transform.position = transform.position + new Vector3(turnSpeed * Time.deltaTime, 0.0f, 0.0f);
        }

        if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A))
        {
            transform.position = transform.position + new Vector3(-turnSpeed * Time.deltaTime, 0.0f, 0.0f);
        }
    }

    private void FixedUpdate()
    {
        float currentForwardForce = forwardForce;

        if (Input.GetKey(KeyCode.W))
        {
            currentForwardForce = forwardForce * 2f;
        }

        playerRb.velocity = new Vector3(playerRb.velocity.x, playerRb.velocity.y, currentForwardForce);
    }
}
