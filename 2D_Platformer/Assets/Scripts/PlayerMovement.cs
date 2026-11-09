using Unity.VisualScripting;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{



    public float m_Speed = 10.0f;
    Rigidbody2D m_Rigidbody2d;
    public float m_JumpPower = 10.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        m_Rigidbody2d = GetComponent<Rigidbody2D>(); 
    }

    // Update is called once per frame
    //Player can move left and right with a and d. Player can jump with space bar.
    void Update()
    {
        float xMove = Input.GetAxisRaw("Horizontal");
        float yMove = Input.GetAxisRaw("Vertical");

        m_Rigidbody2d.linearVelocity = new Vector2(xMove * m_Speed, m_Rigidbody2d.linearVelocity.y);

        //if space is pressed player moves up (jumps)
        if(Input.GetKeyDown(KeyCode.Space))
        {

        m_Rigidbody2d.AddForce(Vector2.up * m_JumpPower, ForceMode2D.Impulse);

        }
    }
}
