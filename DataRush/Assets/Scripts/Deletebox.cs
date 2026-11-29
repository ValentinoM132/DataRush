using UnityEngine;

public class Deletebox : MonoBehaviour
{
    public void OnTriggerExit(Collider other)
    {
        
            Destroy(other.gameObject);
        
    }
}
    
