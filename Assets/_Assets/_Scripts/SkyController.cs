using UnityEngine;

public class SkyController : MonoBehaviour
{
    [SerializeField] private Material skyMaterial;

    [Header("Normal")]
    public Color normalTop;
    public Color normalBottom;

    [Header("Reward")]
    public Color rewardTop;
    public Color rewardBottom;

    [Header("Danger")]
    public Color dangerTop;
    public Color dangerBottom;

    [SerializeField] private float transitionSpeed = 2f;

    private Color currentTop;
    private Color currentBottom;

    private Color targetTop;
    private Color targetBottom;

    private Material runtimeMat; 

    private void Start()
    {
        
        runtimeMat = new Material(skyMaterial);

        
        currentTop = normalTop;
        currentBottom = normalBottom;

        targetTop = normalTop;
        targetBottom = normalBottom;

        ApplyColorsImmediate();
    }

    private void Update()
    {
        currentTop = Color.Lerp(currentTop, targetTop, Time.deltaTime * transitionSpeed);
        currentBottom = Color.Lerp(currentBottom, targetBottom, Time.deltaTime * transitionSpeed);

        runtimeMat.SetColor("_TopColor", currentTop);
        runtimeMat.SetColor("_BottomColor", currentBottom);
    }

    private void ApplyColorsImmediate()
    {
        runtimeMat.SetColor("_TopColor", currentTop);
        runtimeMat.SetColor("_BottomColor", currentBottom);
    }

    
    public void SetNormal()
    {
        targetTop = normalTop;
        targetBottom = normalBottom;
    }

   
    public void SetReward()
    {
        targetTop = rewardTop;
        targetBottom = rewardBottom;

        CancelInvoke();
        Invoke(nameof(SetNormal), 1.5f);
    }

   
    public void SetDanger()
    {
        targetTop = dangerTop;
        targetBottom = dangerBottom;

        CancelInvoke();
        Invoke(nameof(SetNormal), 1.2f);
    }
}