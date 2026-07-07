using UnityEngine;
using DG.Tweening;

public interface IDragableSlot
{
    void OnObjectRemoved(DragableObject obj);
}
public class DragableObject : MonoBehaviour
{
    private Rigidbody rb;
    private Transform holdPoint;
    private IDragableSlot currentSlot;

    [SerializeField] private float placeDuration = 0.25f;
    [SerializeField] private Ease placeEase = Ease.Linear;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    public void Drag(Transform holdPoint)
    {
        ReleaseFromSlot();
        transform.DOKill();
        this.holdPoint = holdPoint;
        //float lerpSpeed = 10f;
        //Vector3 newPos = Vector3.Lerp(this.holdPoint.position, holdPoint.position, lerpSpeed * Time.deltaTime);
        rb.useGravity = false;
        rb.isKinematic = false;
    }
    public void Drop()
    {
        transform.DOKill();
        holdPoint = null;
        rb.useGravity = true;
        //rb.isKinematic = false;
    }
    public void Place(Transform holdPoint, IDragableSlot slot)
    {
        ReleaseFromSlot();
        this.holdPoint = null;
        currentSlot = slot;
        rb.useGravity = false;
        rb.isKinematic = true;

        transform.DOKill(); // на случай повторного Place до завершения предыдущего
        transform.DOMove(holdPoint.position, placeDuration).SetEase(placeEase);
        transform.DORotateQuaternion(holdPoint.rotation, placeDuration).SetEase(placeEase);
    }
    private void ReleaseFromSlot()
    {
        currentSlot?.OnObjectRemoved(this);
        currentSlot = null;
    }
    void FixedUpdate()
    {
        if (this.holdPoint != null)
        {
            float lerpSpeed = 10f * Time.deltaTime;
            Vector3 newPos = Vector3.Lerp(transform.position, holdPoint.position, lerpSpeed);
            Quaternion newQuaternion = Quaternion.Lerp(transform.rotation, holdPoint.rotation, lerpSpeed);
            transform.position = newPos;
            transform.rotation = newQuaternion;
        }
    }

}
