using UnityEngine;

[RequireComponent(typeof(Camera))]
public sealed class Film : MonoBehaviour
{
    Material film;
    void Start() => film=new Material(Resources.Load<Shader>("Patina"));
    void OnRenderImage(RenderTexture source,RenderTexture destination)
    {
        if(film)Graphics.Blit(source,destination,film);
        else Graphics.Blit(source,destination);
    }
    void OnDestroy(){if(film)Destroy(film);}
}
