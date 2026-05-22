using DG.Tweening;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    [SerializeField] private Transform cardsParent;
    [SerializeField] private GameObject optionsCamera;
    [SerializeField] private Transform logo;
    [SerializeField] private Transform toad;
    
    [SerializeField] private Transform nenufarExit;
    
    private Vector3[] _cardsPositions = new Vector3[3];
    
    private void Start()
    {
        optionsCamera.SetActive(false);
        
        _cardsPositions[0] = cardsParent.GetChild(0).position;
        _cardsPositions[1] = cardsParent.GetChild(1).position;
        _cardsPositions[2] = cardsParent.GetChild(2).position;
        

        logo.DOLocalRotate(new Vector3(-14f, 45, 0), 1.0f);

        var index = 0;
        foreach (Transform card in cardsParent)
        {
            card.localScale *= 0.2f;
            card.position = _cardsPositions[index] - new Vector3(0,5,0);
            card.DOMoveY(_cardsPositions[index].y, 2.0f + (index * 0.5f));
            card.DOScale(Vector3.one, 1.5f);
            
            index++;
        }
    }

    public void GoBack()
    {
        optionsCamera.SetActive(false);
    }

    public void PlayGame()
    {
        DOTween.KillAll(true);
        TransitionManager.GetInstance().FadeIn("GameScene");
    }

    public void Options()
    {
        print("Options");
        optionsCamera.SetActive(true);
    }

    public void QuitGame()
    {
        toad.DOJump(nenufarExit.position + (Vector3.up * 0.5f), .5f, 1, 0.8f).OnComplete(() =>
        {
            Application.Quit();
            print("Quit Game");    
        });
        
        
    }
}
