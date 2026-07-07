using UnityEngine;

public abstract class DragableSlotBase<T> : MonoBehaviour, IInteractable, IDragableSlot where T : Component 
{
    [SerializeField] protected Transform holdPoint;

    protected DragableObject dragableObject;
    protected T heldComponent;

    public bool IsOccupied => dragableObject != null;
    public T GetHeldComponent() => heldComponent;
    public DragableObject GetDragObj() => dragableObject;

    public virtual void Interact(Player player)
    {
        if (IsOccupied) return;
        var incoming = player.GetDragableObject();
        if (incoming == null || !incoming.TryGetComponent(out T component)) return;

        if (!CanAccept(component)) return;

        heldComponent = component;
        dragableObject = incoming;
        dragableObject.Place(holdPoint, this);
        player.ClearDragableObject();

        OnPlaced(component);

    }
    public void OnObjectRemoved(DragableObject obj)
    {
        if (obj != dragableObject) return;

        OnRemoved(heldComponent);
        dragableObject = null;
        heldComponent = null;
    }
    protected virtual bool CanAccept(T component) => true;
    protected virtual void OnPlaced(T component) { }
    protected virtual void OnRemoved(T component) { }
}
