using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;


public class FloatingOrigin : MonoBehaviour
{
    public float threshold = 2000f;
    public GameObject trash;

    // Tracks total world offset using double precision
    public Vector3d WorldOffset { get; private set; }

    void LateUpdate()
    {
        Vector3 currentPos = transform.position;

        if (currentPos.magnitude > threshold)
        {
            Debug.Log($"Shifting world by {currentPos} to keep player near origin.");
            ShiftWorld(currentPos);
            gameObject.GetComponent<PlayerController>().agent.Warp(transform.position);
            EndlessGameManager.Instance.RebuildNavMesh();
        }
    }

    private void ShiftWorld(Vector3 offset)
    {
        Debug.Log("Shifting");
        // Shift all root objects in loaded scenes
        for (int i = 0; i < SceneManager.sceneCount; i++)
        {
            Scene scene = SceneManager.GetSceneAt(i);
            if (!scene.isLoaded) continue;

            foreach (GameObject rootObj in scene.GetRootGameObjects())
            {
                rootObj.transform.position -= offset;
            }
        }

        trash.gameObject.GetComponent<PlayerController>().agent.Warp(trash.gameObject.transform.position = gameObject.transform.position - (gameObject.transform.forward * 50));
        
        
        // Accumulate true position if needed
        WorldOffset += new Vector3d(offset);

        // Sync physics transforms immediately
        Physics.SyncTransforms();
    }
}

public struct Vector3d
{
    public double x, y, z;
    public Vector3d(Vector3 v) { x = v.x; y = v.y; z = v.z; }
    public static Vector3d operator +(Vector3d a, Vector3d b) =>
        new Vector3d { x = a.x + b.x, y = a.y + b.y, z = a.z + b.z };
}

