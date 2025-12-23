using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    public Transform target;
    private Vector3 offset;

    void Start()
    {
        if (target != null)
        {
            // Kameranýn sahnedeki baþlangýç pozisyonuna göre offset'i hesapla
            offset = transform.position - target.position;
            offset.z += 0.21f;
            offset.x += 0.03f;
        }
    }

    void LateUpdate()
    {
        if (target == null) return;

        // Kamera pozisyonunu korunan offset ile ayarla
        transform.position = target.position + offset;

        // Ýstersen LookAt býrakabilirsin ya da aþaðýdaki gibi ekleyebilirsin
        transform.LookAt(target);
    }
}
