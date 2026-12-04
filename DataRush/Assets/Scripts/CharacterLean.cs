using UnityEngine;

public class CharacterLean : MonoBehaviour
{
    public GameObject source;     // object whose Y rotation is read
    public Transform pivotJoint;  // joint that receives the inverted Y rotation

    private void LateUpdate()
    {
        Vector3 euler = pivotJoint.localEulerAngles;
        euler.z = -(source.transform.localEulerAngles.z);
        pivotJoint.localEulerAngles = euler;
    }
}
