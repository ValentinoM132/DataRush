using UnityEngine;
using UnityEngine.AI;

public class PlayerController : MonoBehaviour
{

    public Transform targetTransform;
    public NavMeshAgent agent;
    [SerializeField] private GameObject[] UITurnOff;
   
    private NavMeshPath path;

    void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        path = new NavMeshPath();
    }

    public void MoveTo(Vector3 targetPosition)
    {
        // Sample the position first in case the rebuild slightly shifted the mesh edges
        if (NavMesh.SamplePosition(targetPosition, out NavMeshHit hit, 2.0f, NavMesh.AllAreas))
        {
            // Calculate synchronously without putting the agent into a "pathPending" pause
            if (NavMesh.CalculatePath(transform.position, hit.position, NavMesh.AllAreas, path))
            {
                if (path.status == NavMeshPathStatus.PathComplete || path.status == NavMeshPathStatus.PathPartial)
                {
                    agent.SetPath(path);
                }
            }
        }
    }
   

    void Update()
    {
        if (targetTransform != null)
        {
            MoveTo(targetTransform.position);
        }
        if (agent.remainingDistance <= agent.stoppingDistance && !agent.pathPending && targetTransform.CompareTag("End") && agent.path != null)
        {
            EndLevel();
        }
    }

    void EndLevel()
    {
        GameManager.Instance.InitializeWinScreen();
        SoundManager.Instance.PlaySound("WinSound", .5f);
        foreach (GameObject uiElement in UITurnOff)
        {
            if (uiElement != null && uiElement.activeSelf)
            {
                uiElement.SetActive(false);
            }
        }
    }
}
