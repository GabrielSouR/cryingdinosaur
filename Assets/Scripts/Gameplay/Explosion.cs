using UnityEngine;

public class AutoDestroyAfterAnim : MonoBehaviour
{
    private Animator _anim;

    void Awake()
    {
        _anim = GetComponent<Animator>();
        _anim.updateMode = AnimatorUpdateMode.UnscaledTime;
        
        var clips = _anim.runtimeAnimatorController.animationClips;
        if (clips != null && clips.Length > 0)
        {
            Destroy(gameObject, clips[0].length);
        }
        else
        {
            Destroy(gameObject, 1f);
        }
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }
}
