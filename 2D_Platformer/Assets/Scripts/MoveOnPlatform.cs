using UnityEngine;

public class MoveOnPlatform : MonoBehaviour
{
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("MovingPlatform"))
        {
            //sets the platform to parent
            //allows player to move with the platform
            transform.SetParent(collision.transform);

        }
        
        void OnCollisionExit2D(Collision2D collision)
        {
            if (collision.gameObject.CompareTag("MovingPlatform"))
            {
                //sets parent back so player can move freely from the platform
                transform.SetParent(null);
            }
        }
    }



}
