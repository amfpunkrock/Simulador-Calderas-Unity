using UnityEngine;

public class ObjetoDeteccionDeInterfaz : MonoBehaviour
{


    public float detectionRadius = 5f;
    public LayerMask detectionLayer = 3;

    

    void Update()
    {
        DetectObjects();
    }

    void DetectObjects()
    {
        Collider[] detectedColliders = Physics.OverlapSphere(transform.position, detectionRadius, detectionLayer);

        foreach(Collider collider in detectedColliders)
        {
            IInteract interact = collider.GetComponent<IInteract>();
            if (interact != null)
            {
                interact.Interact();
            }
           
        }
    }   

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRadius);
    }
}
