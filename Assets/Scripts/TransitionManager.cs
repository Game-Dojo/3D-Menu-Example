using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class TransitionManager : MonoBehaviour
{
    private static TransitionManager _instance;
    private static readonly int Fade1 = Animator.StringToHash("Fade");
    private Animator _animator;
    
    private void Awake()
    {
        if (_instance == null)
            _instance = this;
        else
            Destroy(this.gameObject);
        
        _animator = GetComponent<Animator>();
    }

    public void FadeIn( string sceneName )
    {
        _animator.SetTrigger(Fade1);
        StartCoroutine(nameof(Fade), sceneName);
    }

    private IEnumerator Fade(string sceneName)
    {
        var fadeDuration = _animator.GetCurrentAnimatorStateInfo(0).length;
        yield return new WaitForSeconds(fadeDuration);
        SceneManager.LoadScene(sceneName);
    }

    public static TransitionManager GetInstance() => _instance;
}
