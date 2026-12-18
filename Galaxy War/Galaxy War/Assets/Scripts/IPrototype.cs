using UnityEngine;

public interface IPrototype<T> where T : MonoBehaviour
{
    T Clone(Vector3 position, Quaternion rotation);
}