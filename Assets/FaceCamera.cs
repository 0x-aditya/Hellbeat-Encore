using UnityEngine;

public class FaceCamera : MonoBehaviour
{


    private Camera _cam;

    void LateUpdate()
    {
        if (_cam == null)
            _cam = Camera.main;

        if (_cam == null)
            return;


        Vector3 dir = transform.position - _cam.transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(dir);

    }
}