using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraDirector : MonoBehaviour
{
    public Transform cameraRig;

    public IEnumerator FocusBetween(List<Transform> targets, float dwell = 1.5f)
    {
        if (targets == null || targets.Count == 0) yield break;
        foreach (var t in targets)
        {
            FocusOn(t);
            yield return SmoothZoom(35f, 0.4f);
            yield return new WaitForSeconds(dwell);
        }
    }

    public void FocusOn(Transform t)
    {
        if (!t) return;
        if (cameraRig)
        {
            cameraRig.position = t.position + new Vector3(0, 1.6f, -3.5f);
            cameraRig.LookAt(t.position + Vector3.up * 1.5f);
        }
    }

    public IEnumerator SmoothZoom(float targetFov, float time)
    {
        Camera cam = Camera.main;
        if (!cam) yield break;
        float start = cam.fieldOfView;
        float t = 0f;
        while (t < time)
        {
            t += Time.deltaTime;
            cam.fieldOfView = Mathf.Lerp(start, targetFov, t / time);
            yield return null;
        }
    }
}
