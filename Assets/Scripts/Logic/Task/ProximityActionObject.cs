using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
/// <summary>
/// Ein Objekt das an ein anderes angenähert wird und durch Verwendung des Objektes oder automatisch den Task erfüllen.  
/// </summary>
public class ProximityActionObject : InteractableObject
{
    public InputActionReference toggleReference = null;
    public float distance = 0.1f;
    public bool hasToBeUsed = true;
    private GameObject touchTarget;
    private Collider ownCollider;
    private Collider targetCollider;
    private bool inRange = false;
    private Animator anim;
    private bool activated = false;
    private void Start()
    {
        anim = this.GetComponent<Animator>();
    }
    // Setzt das Ziel des TouchObjects
    private void FixedUpdate()
    {
        if (touchTarget == null )
            return;

        //if (ownCollider == null)
            //return;

        // Nächste Punkte der beiden Collider bestimmen
        //Vector3 pointOwn = ownCollider.ClosestPoint(
        //    touchTarget.transform.position
        //);

        //Vector3 pointTarget = targetCollider.ClosestPoint(
        //    transform.position
        //);

        //float currentDistance = Vector3.Distance(
        //    pointOwn,
        //    pointTarget
        //);
        float currentDistance = Vector3.Distance(touchTarget.transform.position, transform.position);

        inRange = currentDistance <= distance;

        // Automatische Aktivierung
        if (inRange && !hasToBeUsed && !activated)
        {
            activated = true;
            StartCoroutine(EventAnimation());
            //GetComponent<MaterialFetcher>().MaterialChange(gameObject, touchTarget, "liquid");
            taskfinished = true;
        }
    }

    public void SetTouchTarget(GameObject touchTarger) => touchTarget = touchTarger;
    private void Toggle(InputAction.CallbackContext context)
    {
        
        if (inRange && !activated)
        {
            activated = true;
            StartCoroutine(EventAnimation());
            GetComponent<MaterialFetcher>().MaterialChange(gameObject,touchTarget,"liquid");
            taskfinished = true;
        }
    }
    IEnumerator EventAnimation()
    {
        if(anim != null)
        {
            anim.SetTrigger("reinpumpen");
        }
        yield return new WaitForSeconds(1.3f);
    }
    public void SetTarget(GameObject touchTarger) 
    { 
        touchTarget = touchTarger;
        inRange = false;
        activated = false;
    }
    public bool GetInRange()
    {
        return inRange;
    }
    private void Awake() { 
        toggleReference.action.started += Toggle;
    }

    private void OnDestroy() => toggleReference.action.started -= Toggle;
}
