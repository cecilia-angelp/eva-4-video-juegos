using UnityEngine;

public class MirarCamara : MonoBehaviour
{
    void LateUpdate()
    {
        Camera camara = Camera.main;
        if (camara == null) return;

        // cartel
        Vector3 haciaCamara = camara.transform.position - transform.position;
        haciaCamara.y = 0f;
        if (haciaCamara.sqrMagnitude > 0.001f)
        {
            transform.rotation = Quaternion.LookRotation(-haciaCamara);
        }
    }
}
