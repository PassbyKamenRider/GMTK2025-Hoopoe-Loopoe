using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public static bool isPausing;

    public static Building.BuildingType lastBuildingType;
    public static int lastBuildingLevel;
    public static int buildingCount;

    [Header("Resources")]
    public float pops = 50f;
    public float industry = 50f;
    public float force = 50f;
    [SerializeField] float lowThreshold;
    [SerializeField] float highThreshold;

    [Header("Resources UI")]
    [SerializeField] SliderRotate[] sliders;
    [SerializeField] MaskManager maskManager;
    [Header("Pause UI")]
    [SerializeField] Image pauseSprite;
    [SerializeField] Sprite[] pauseButtons;
    [Header("End UI")]
    [SerializeField] GameObject endMenu;
    [SerializeField] TextMeshProUGUI buildingCountText;
    [SerializeField] PlayerMovement playerMovement;
    [SerializeField] GameObject[] level1Images;
    [SerializeField] GameObject[] level2Images;
    [SerializeField] GameObject[] level3Images;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        Time.timeScale = 1.0f;
        if (AudioManager.Instance) AudioManager.Instance.ResetBGM();
    }

    public void PauseGame()
    {
        Time.timeScale = Mathf.Abs(Time.timeScale - 1);
        isPausing = Time.timeScale == 0f;
        pauseSprite.sprite = isPausing ? pauseButtons[1] : pauseButtons[0];
    }

    public void ChangeResource(Building.BuildingType type, float amount)
    {
        float newVal = 0f;
        switch (type)
        {
            case Building.BuildingType.Pop:
                pops += amount;
                newVal = pops;
                sliders[(int)type].UpdateSlider(pops);
                break;
            case Building.BuildingType.Industry:
                industry += amount;
                newVal = industry;
                sliders[(int)type].UpdateSlider(industry);
                break;
            case Building.BuildingType.Force:
                force += amount;
                newVal = force;
                sliders[(int)type].UpdateSlider(force);
                break;
        }

        //Debug.Log($"{type} changed by {amount}, new value: {newVal}");

        bool hasDanger = pops <= lowThreshold || pops >= highThreshold ||
                     industry <= lowThreshold || industry >= highThreshold ||
                     force <= lowThreshold || force >= highThreshold;

        maskManager.UpdateMask(hasDanger);
        if (AudioManager.Instance) AudioManager.Instance.UpdateBGM(hasDanger);

        if (pops <= 0 || pops >= 100 ||
            industry <= 0 || industry >= 100 ||
            force <= 0 || force >= 100)
        {
            GameEnd();
        }
    }

    public void GameEnd()
    {
        buildingCountText.text = "Buildings Destroyed:\n" + buildingCount.ToString();
        switch(lastBuildingLevel)
        {
            case 0:
            level1Images[(int)lastBuildingType].SetActive(true);
            break;

            case 1:
            level2Images[(int)lastBuildingType].SetActive(true);
            break;

            case 2:
            level3Images[(int)lastBuildingType].SetActive(true);
            break;
        }

        Time.timeScale = 0f;
        if (AudioManager.Instance) AudioManager.Instance.PlayFailAudio();
        endMenu.SetActive(true);
    }

    public void Restart()
    {
        buildingCount = 0;
        Time.timeScale = 1f;
        isPausing = false;
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
}
