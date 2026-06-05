//adress in unity : Assets > Scripts > Character> Interface
using UnityEngine;
public interface IRotation
{
    public Quaternion rotate(Vector3 direction, float softTime);
}
