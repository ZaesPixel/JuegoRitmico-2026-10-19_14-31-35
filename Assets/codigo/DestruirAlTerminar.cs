using UnityEngine;

public class DestruirAlTerminar : MonoBehaviour
{
    public float margenExtra = 0.02f;

    void Start()
    {
        Animator anim = GetComponent<Animator>();
        float duracion = 0.25f;

        if (anim != null && anim.runtimeAnimatorController != null)
        {
            AnimationClip[] clips = anim.runtimeAnimatorController.animationClips;
            if (clips != null && clips.Length > 0 && clips[0] != null)
            {
                duracion = clips[0].length;
            }
        }

        Destroy(gameObject, duracion + margenExtra);
    }
}
