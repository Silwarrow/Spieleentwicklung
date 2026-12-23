using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DynamicShadow : MonoBehaviour
{
    DecalProjector projector;

    [SerializeField] LayerMask Terrain;
    [SerializeField] float minSize = 4f;
    [SerializeField] float maxSize = 8f;
    [SerializeField] float maxDistance = 20f;

    void Start()
    {
        projector = GetComponent<DecalProjector>();

        if (Physics.Raycast(transform.position, Vector3.down,
    out RaycastHit hit, maxDistance, Terrain))
        {
            float t = hit.distance / maxDistance;

            float size = Mathf.Lerp(minSize, maxSize, t);

            projector.size = new Vector3(
                size, size, projector.size.z);

            projector.fadeFactor = Mathf.Lerp(1f, 0f, t);
        }
        else
        {
            projector.fadeFactor = 0f;
        }
    }
}
