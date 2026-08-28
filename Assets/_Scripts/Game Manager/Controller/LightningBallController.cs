using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(SphereCollider))]
public class LightningSpherePersistent : MonoBehaviour
{
    public int maxTargets = 5;
    public float jaggedness = 0.3f;
    public int segments = 8;
    public LineRenderer[] lightningLines;

    private List<IDController> targetsInRange = new List<IDController>();
    private IDController[] activeTargets;

    private void Awake()
    {
        SphereCollider col = GetComponent<SphereCollider>();
        col.isTrigger = true;

        activeTargets = new IDController[maxTargets];

        foreach (var lr in lightningLines)
        {
            if (lr != null) lr.positionCount = 0;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Other Player"))
        {
            return;
        }
        
        var idc = other.GetComponent<IDController>();
        if (idc != null && !targetsInRange.Contains(idc))
        {
            targetsInRange.Add(idc);
            AssignTargets();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        var idc = other.GetComponent<IDController>();
        if (idc != null && targetsInRange.Contains(idc))
        {
            targetsInRange.Remove(idc);
            for (int i = 0; i < activeTargets.Length; i++)
            {
                if (activeTargets[i] == idc)
                {
                    activeTargets[i] = null;
                    lightningLines[i].positionCount = 0;
                }
            }
            AssignTargets();
        }
    }

    private void Update()
    {
        for (int i = 0; i < activeTargets.Length; i++)
        {
            if (activeTargets[i] != null)
            {
                DrawJaggedLightning(lightningLines[i], transform.position, activeTargets[i].transform.position);
            }
        }
    }

    private void AssignTargets()
    {
        for (int i = 0; i < activeTargets.Length; i++)
        {
            if (activeTargets[i] == null)
            {
                foreach (var t in targetsInRange)
                {
                    if (!IsTargetActive(t))
                    {
                        activeTargets[i] = t;
                        break;
                    }
                }
            }
        }
    }

    private bool IsTargetActive(IDController target)
    {
        for (int i = 0; i < activeTargets.Length; i++)
        {
            if (activeTargets[i] == target) return true;
        }
        return false;
    }

    private void DrawJaggedLightning(LineRenderer lr, Vector3 start, Vector3 end)
    {
        if (lr == null) return;
        lr.positionCount = segments + 1;

        for (int i = 0; i <= segments; i++)
        {
            float t = i / (float)segments;
            Vector3 pos = Vector3.Lerp(start, end, t);
            pos += Random.insideUnitSphere * jaggedness;
            lr.SetPosition(i, pos);
        }
    }
}
