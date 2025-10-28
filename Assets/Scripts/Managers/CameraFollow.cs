//using UnityEngine;

//public class CameraFollow : MonoBehaviour
//{
//    public Transform orb1;
//    public Transform orb2;
//    public float smooth = 2f;

//    void LateUpdate()
//    {
//        if (orb1 == null || orb2 == null) return;
//        Vector3 center = (orb1.position + orb2.position) / 2f;
//        Vector3 newPos = new Vector3(center.x, center.y, transform.position.z);
//        transform.position = Vector3.Lerp(transform.position, newPos, Time.deltaTime * smooth);
//    }
//}
