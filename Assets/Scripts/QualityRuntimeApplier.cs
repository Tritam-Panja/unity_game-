using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

/// <summary>
/// Adjusts post-processing overrides, camera post-processing pass, and particles to match the active URP quality level.
/// </summary>
public static class QualityRuntimeApplier
{
    public static void ApplyToCurrentScene()
    {
        int q = QualitySettings.GetQualityLevel();

        var cam = Camera.main;
        if (cam != null && cam.TryGetComponent<UniversalAdditionalCameraData>(out var camData))
        {
            camData.renderPostProcessing = q >= 1;
        }

        var vol = Object.FindAnyObjectByType<Volume>();
        if (vol != null)
        {
            vol.enabled = q >= 1;
            if (vol.sharedProfile != null)
            {
                var p = vol.sharedProfile;
                if (p.TryGet<Bloom>(out var bloom)) bloom.active = q >= 1;
                if (p.TryGet<Tonemapping>(out var tone)) tone.active = q >= 1;
                if (p.TryGet<ColorAdjustments>(out var color)) color.active = q >= 2;
                if (p.TryGet<Vignette>(out var vig)) vig.active = q >= 2;
            }
        }

        var amb = GameObject.Find("AmbientParticles");
        if (amb != null)
        {
            amb.SetActive(q >= 1);
        }

        foreach (var coin in Object.FindObjectsByType<Coin>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var sp = coin.transform.Find("CoinSparkle");
            if (sp != null) sp.gameObject.SetActive(q >= 1);
        }
    }
}
