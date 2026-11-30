using System.Collections;
using Unity.AI.Navigation;
using UnityEngine;

public class EndlessGameManager : MonoBehaviour
{
    public GameObject nextConnection;
    public GameObject[] Prefabs;
    public GameObject endPoint;
    public GameObject player;
    public float threshold = 100f;
    [SerializeField] private NavMeshSurface surface;
    public static EndlessGameManager Instance { get; private set; }

    void Awake()
    {
        Instance = this;
    }

    // Call this whenever your level geometry changes
    public void RebuildNavMesh()
    {
        // Rebuilds smoothly without freezing the main thread
        surface.BuildNavMesh();
    }


    void Start()
    {
        for (int i = 0; i < 5; i++)
        {
            GameObject nextPrefab = Instantiate(Prefabs[Random.Range(0, Prefabs.Length)], nextConnection.transform.position, Quaternion.identity);
            nextPrefab.transform.rotation = nextConnection.transform.rotation;
            GameObject start = nextPrefab.transform.Find("Start").gameObject;
            start.transform.position = nextConnection.transform.position;
            nextPrefab.transform.parent = nextConnection.transform.parent.parent;
            nextConnection = start.transform.Find("End").gameObject;
            endPoint.transform.position = nextConnection.transform.position;
            endPoint.transform.LookAt(nextConnection.transform.position);
        }
        RebuildNavMesh();
        StartCoroutine(generateLevelTimer());
    }

    public IEnumerator FloatingPointReset()
    {
        while (true)
        {
            yield return new WaitForSeconds(1f);
            endPoint.transform.position = nextConnection.transform.position;
            endPoint.transform.LookAt(nextConnection.transform.position);
        }
    }
    public IEnumerator generateLevelTimer()
    {
        while (true)
        {
            yield return new WaitForSeconds(4f);
            GenerateLevel();
        }
    }
    public  void GenerateLevel()
    {
        GameObject nextPrefab = Instantiate(Prefabs[Random.Range(0, Prefabs.Length)], nextConnection.transform.position, Quaternion.identity);
        
        nextPrefab.transform.rotation = nextConnection.transform.rotation;
        GameObject start = nextPrefab.transform.Find("Start").gameObject;
        start.transform.position = nextConnection.transform.position;
        nextPrefab.transform.parent = nextConnection.transform.parent.parent;
        nextConnection = start.transform.Find("End").gameObject;
        endPoint.transform.position = nextConnection.transform.position;
        endPoint.transform.LookAt(nextConnection.transform.position);
        RebuildNavMesh();  
    }
    // Update is called once per frame
    void Update()
    {
        if((player.transform.position - endPoint.transform.position).magnitude < threshold )
        {
            Debug.Log("TOOCLOSE");
            GenerateLevel();
            GenerateLevel();
            GenerateLevel();
        }
    }
}
