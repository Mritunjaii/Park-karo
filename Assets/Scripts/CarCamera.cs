using UnityEngine;

public class CarCamera : MonoBehaviour
{
    public Transform target { get; set; }
    public Vector3 offset = new Vector3(0f, 0f, 0f);

    public float followSpeed = 5f;
    public float rotationSpeed = 5f;

    void FixedUpdate()
    {
        if (target == null) return;

        Vector3 desiredPosition = target.position + offset;

        // Smoothly move camera
        transform.position = Vector3.Lerp(
            transform.position,
            desiredPosition,
            followSpeed * Time.fixedDeltaTime
        );

        //Always look at car
        // Quaternion desiredRotation = Quaternion.LookRotation(
        //     target.position - transform.position
        // );

        // transform.rotation = Quaternion.Slerp(
        //     transform.rotation,
        //     desiredRotation,
        //     rotationSpeed * Time.fixedDeltaTime
        // );
    }

}
