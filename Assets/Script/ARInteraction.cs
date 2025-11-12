using UnityEngine;
using System.Collections.Generic; // ⚠️ KURANG IMPORT INI

public abstract class ARInteraction : MonoBehaviour
{
    private List<ARInteraction> _interactables = new List<ARInteraction>();
    
    protected enum State // ⚠️ Huruf kapital: state → State
    {
        Idle, Active
    }
    
    protected State ARObjectState = State.Idle;
    
    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent<ARInteraction>(out var interactable))
        {
            AddInteractable(interactable);
        }
    }
    
    private void OnTriggerExit(Collider other)
    {
        if(other.TryGetComponent<ARInteraction>(out var interactable))
        {
            RemoveInteractable(interactable);
        }
    }

    protected void AddInteractable(ARInteraction interactable)
    {
        _interactables.Add(interactable);
        SetState(State.Active);
    }

    protected void RemoveInteractable(ARInteraction interactable) // ⚠️ Kurang return type "void"
    {
        _interactables.Remove(interactable);
        if(_interactables.Count == 0) SetState(State.Idle);
    }

    private void OnDisable()
    {
        foreach(var interactable in _interactables)
        {
            interactable.RemoveInteractable(this);
        }
        _interactables.Clear();
        SetState(State.Idle);
    }

    protected virtual void SetState(State state)
    {
        ARObjectState = state;
    }
}