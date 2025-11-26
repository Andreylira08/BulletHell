using UnityEngine;

public static class Vector3Extensions
{
    public static Vector3 RotateAroundY(this Vector3 originalVector, float rotateAngleInDegrees)
    {
        Quaternion rotation = Quaternion.AngleAxis(rotateAngleInDegrees, Vector3.up);
        return rotation * originalVector;
    }
    
    public static Vector3 RotateAround(this Vector3 originalVector, Vector3 axis, float rotateAngleInDegrees)
    {
        Quaternion rotation = Quaternion.AngleAxis(rotateAngleInDegrees, axis);
        return rotation * originalVector;
    }
}