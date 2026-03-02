using UnityEngine;

public class ScreenManager : MonoBehaviour
{
    [Header("Screens")]
    public GameObject screenMainMenu;
    public GameObject screenPlay;
    public GameObject screenCardList;
    public GameObject screenCardDetail;

    public void OpenMainMenu() => ShowOnly(screenMainMenu);
    public void OpenPlay() => ShowOnly(screenPlay);
    public void OpenCardList() => ShowOnly(screenCardList);
    public void OpenCardDetail() => ShowOnly(screenCardDetail);

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("Quit requested (won't quit in Editor).");
#else
        Application.Quit();
#endif
    }

    private void ShowOnly(GameObject target)
    {
        if (target == null)
        {
            Debug.LogError("[ScreenManager] Target screen is null.");
            return;
        }

        screenMainMenu?.SetActive(false);
        screenPlay?.SetActive(false);
        screenCardList?.SetActive(false);
        screenCardDetail?.SetActive(false);

        target.SetActive(true);
    }
}