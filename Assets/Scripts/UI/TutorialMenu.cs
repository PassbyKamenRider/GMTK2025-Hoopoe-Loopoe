using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TutorialMenu : MonoBehaviour
{
    [SerializeField] GameObject[] pages;
    [SerializeField] Image displayImage;
    [SerializeField] GameObject prevButton;
    private int currentPage = 0;

    void Start()
    {
        ShowPage(0);
    }

    public void NextPage()
    {
        currentPage++;
        if (currentPage >= pages.Length)
        {
            SceneManager.LoadScene("Main");
        }
        else
        {
            ShowPage(currentPage);
        }
    }

    public void PrevPage()
    {
        if (currentPage <= 0) return;

        currentPage--;
        ShowPage(currentPage);
    }

    private void ShowPage(int index)
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(i == index);
        }

        prevButton.SetActive(index > 0);
    }
}
