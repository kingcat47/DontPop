using System.Collections.Generic;
using UnityEngine;

public class BalloonDeflation : MonoBehaviour
{
    private BallonMovement movement;

    private readonly List<(SkinnedMeshRenderer renderer, int soft, int deflated)> shapes
        = new();

    private void Awake()
    {
        movement = GetComponentInParent<BallonMovement>();

        foreach (var renderer in GetComponentsInChildren<SkinnedMeshRenderer>())
        {
            var mesh = renderer.sharedMesh;

            if (mesh == null)
                continue;

            int soft = mesh.GetBlendShapeIndex("Soft");
            int deflated = mesh.GetBlendShapeIndex("Deflated");

            if (soft >= 0 && deflated >= 0)
                shapes.Add((renderer, soft, deflated));
        }
    }

    private void LateUpdate()
    {
        if (movement == null)
            return;

        float air = movement.Air01;
        float deflated = Mathf.InverseLerp(0.45f, 0f, air);
        float soft = Mathf.InverseLerp(1f, 0.45f, air) * (1f - deflated);

        foreach (var shape in shapes)
        {
            shape.renderer.SetBlendShapeWeight(shape.soft, soft * 100f);
            shape.renderer.SetBlendShapeWeight(shape.deflated, deflated * 100f);
        }
    }
}