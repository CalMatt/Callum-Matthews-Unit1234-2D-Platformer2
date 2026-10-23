using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public Transform PointA, PointB;
    public float Speed = 2f;
    private Vector3 target;
    void Start()
    {
        target = PointB.position;
    }

    // Update is called once per frame
    void Update()
    {
        //Move the platform to the target point
        transform.position = Vector3.MoveTowards(transform.position, target, Speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, target) < 0.1f)
        {
            //changes the target point from A to B
            target = target == PointA.position ? PointB.position : PointA.position;
        }
    }
}
