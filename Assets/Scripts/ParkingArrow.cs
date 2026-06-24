using UnityEngine;

public class ParkingArrow : MonoBehaviour
{
    public Transform target;
    public Transform position;
    [SerializeField] Vector3 offset = new Vector3(0, 2f, 0);

    void Update()
    {
        if (target == null || position == null) return;
        // Follow current car
        transform.position = position.position + offset;

        // Direction toward parking spot
        Vector3 direction = target.position - transform.position;
        direction.y = 0;

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }
    }

    public void SetTarget(Transform newTarget,Transform newFollowTarget)
    {
        target = newTarget;
        position = newFollowTarget;
    }
}