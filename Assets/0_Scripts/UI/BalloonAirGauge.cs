using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(RawImage))]
public sealed class BalloonAirGauge : MonoBehaviour
{
    private static readonly int AirAmount = Shader.PropertyToID("_AirAmount");

    [SerializeField] private BallonMovement balloon;

    private Material gaugeMaterial;

    private void Awake()
    {
        RawImage image = GetComponent<RawImage>();
        gaugeMaterial = new Material(image.material);
        image.material = gaugeMaterial;
        LateUpdate();
    }

    private void LateUpdate()
    {
        if (balloon != null)
            gaugeMaterial.SetFloat(AirAmount, balloon.Air01);
    }

    private void OnDestroy()
    {
        Destroy(gaugeMaterial);
    }
}
