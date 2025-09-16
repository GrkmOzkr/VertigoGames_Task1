using UnityEngine;
using UnityEngine.UI;

public class BG_RiflesAnim : MonoBehaviour
{
    public Image image;                 
    public float speedY = -0.05f;
    public bool useUnscaledTime = true; 
    [SerializeField] string textureProperty = "_BaseMap";

    Material runtimeMat;
    float yOffset;

    void Reset() { image = GetComponent<Image>(); }
    void Awake() { if (!image) image = GetComponent<Image>(); }

    void OnEnable()
    {
        if (!Application.isPlaying || !image) return;

        var srcMat = image.material != null ? image.material : image.materialForRendering;
        if (srcMat != null)
        {
            runtimeMat = new Material(srcMat);
            runtimeMat.name = srcMat.name + " (Instance)";
            image.material = runtimeMat;
        }
    }

    void OnDisable()
    {
        if (Application.isPlaying && runtimeMat)
        {
            Destroy(runtimeMat);
            runtimeMat = null;
        }
    }

    void Update()
    {
        if (!Application.isPlaying || runtimeMat == null) return;

        float dt = useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
        yOffset = Mathf.Repeat(yOffset + speedY * dt, 1f);

        var off = runtimeMat.GetTextureOffset(textureProperty);
        off.y = yOffset;
        runtimeMat.SetTextureOffset(textureProperty, off);
    }
}
