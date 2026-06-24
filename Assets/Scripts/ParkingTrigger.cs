using UnityEngine;

public class ParkingTrigger : MonoBehaviour
{
    [field: SerializeField]
    public ArcadeCar Car { get; private set; }

    [SerializeField] bool parked;
    [SerializeField] bool velocityCheck;
    [SerializeField] bool angleCheck;
    [SerializeField] bool wheelCheck;

    private BoxCollider col;
    int wheelsInside;

    public event System.Action<ArcadeCar> OnParked;

    void Awake()
    {
        col= GetComponent<BoxCollider>();
    }

    void OnTriggerEnter(Collider other)
    {
        ArcadeCar car = other.GetComponentInParent<ArcadeCar>();

        if (car == null)
            return;

        Car = car;
        wheelsInside++;
    }

    void OnTriggerExit(Collider other)
    {
        ArcadeCar car = other.GetComponentInParent<ArcadeCar>();

        if (car == null)
            return;

        wheelsInside--;

        if (wheelsInside <= 0)
        {
            wheelsInside = 0;
            Car = null;
            parked = false;
        }
    }

    void Update()
    {
        if (Car == null)
            return;

        Rigidbody rb = Car.GetComponent<Rigidbody>();

        velocityCheck = rb.linearVelocity.magnitude <= 0.52f;

        float angle = Mathf.Abs(
            Mathf.DeltaAngle(
                Car.transform.eulerAngles.y,
                transform.eulerAngles.y
            )
        );

        angleCheck = angle < 5f || Mathf.Abs(angle - 180f) < 5f;

        wheelCheck = true;

        foreach (ArcadeCarWheel wheel in Car.Wheels)
        {
            if (!col.bounds.Contains(wheel.wheelCollider.transform.position))
            {
                wheelCheck = false;
                break;
            }
        }

        parked = velocityCheck && angleCheck && wheelCheck;

        if (parked && OnParked != null)
        {
            OnParked?.Invoke(Car);
        }
    }
}