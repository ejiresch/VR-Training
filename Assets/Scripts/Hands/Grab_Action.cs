using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.XR.Interaction.Toolkit;

public class Grab_Action : MonoBehaviour
{
    [SerializeField] private XRDirectInteractor directInteractor;
    [SerializeField] private XRInteractionManager interactionManager;

    private XRGrabInteractable grabbedObject;

    public InputActionReference clip = null;
    public InputActionReference spritze = null;
    public InputActionReference manomenter = null;

    public void Start()
    {
        interactionManager = FindAnyObjectByType<XRInteractionManager>();
    }
    public void OnGesturePerformed()
    {
        Debug.Log("Gesture performed");

        if (directInteractor == null || interactionManager == null)
        {
            Debug.LogError("Assign the Direct Interactor and Interaction Manager.");
            return;
        }

        if (grabbedObject != null)
            return;

        Debug.Log(directInteractor.interactablesHovered.Count);
        foreach (var target in directInteractor.interactablesHovered)
        {
            Debug.Log("We in foreach");
            if (target is XRGrabInteractable grab)
            {
                interactionManager.SelectEnter(directInteractor, grab);
                grabbedObject = grab;
                Debug.Log("Attempted to grab: " + grab.name);
                
                return;
            }
        }

        Debug.Log("Gesture detected, but no grabbable object is hovered.");
    }

    public void OnGestureEnded()
    {
        Debug.Log("Gesture ended");

        if (interactionManager == null || directInteractor == null ||
            grabbedObject == null)
            return;

        interactionManager.SelectExit(directInteractor, grabbedObject);
        grabbedObject = null;
    }

    public void Interact_Start()
    {
        Debug.Log("Start Interact");
        clip.action.performed?.Invoke(new InputAction.CallbackContext());
    }

    public void Interact_End()
    {
        Debug.Log("End Interact");
    }
}
