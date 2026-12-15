using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

public class S_GlobalVolume : MonoBehaviour
{
    [SerializeField] private Volume gVolume;
    private float currentValue;

    [SerializeField] private Vector2 vignetteRange = new Vector2(0.25f, 0.55f);
    [SerializeField] private Vector2 saturationRange = new Vector2(-20f, -60f);
    [SerializeField] private Vector2 aberrRange = new Vector2(-10, 10);

    private Vignette vignette;
    private ColorAdjustments colorAdj;
    private ChromaticAberration cAberr;

    private void Awake()
    {
        gVolume.profile.TryGet(out vignette);
        gVolume.profile.TryGet(out colorAdj);
        gVolume.profile.TryGet(out cAberr);
    }

    private void Start()
    {
        GameManager.instance.onSuspicionChanged += onSuspicionChanged;

        currentValue = GameManager.instance.suspicionValue / 100f;
        apply(currentValue);
    }

    private void OnDestroy()
    {
        if (GameManager.instance != null)
            GameManager.instance.onSuspicionChanged -= onSuspicionChanged;
    }

    private void onSuspicionChanged(float value)
    {
        currentValue = value / 100f;
    }

    private void Update()
    {
        apply(currentValue);
    }

    private void apply(float value)
    {
        if (vignette != null) vignette.intensity.Override(Mathf.Lerp(vignetteRange.x, vignetteRange.y, value));

        if (colorAdj != null)  colorAdj.saturation.Override(Mathf.Lerp(saturationRange.x, saturationRange.y, value));
        if (cAberr != null) cAberr.intensity.Override(Mathf.Lerp(aberrRange.x, aberrRange.y, value));
    }
}
