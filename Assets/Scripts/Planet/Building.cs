using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class TransformEvent : UnityEvent<Transform> { }

public class Building : MonoBehaviour
{
    [SerializeField] Sprite[] popSprites;
    [SerializeField] Sprite[] industrySprites;
    [SerializeField] Sprite[] forceSprites;
    [SerializeField] Sprite[] popSelected;
    [SerializeField] Sprite[] industrySelected;
    [SerializeField] Sprite[] forceSelected;

    [SerializeField] SpriteRenderer arrow;
    [SerializeField] Sprite[] arrowSprites;

    public enum BuildingType { Pop, Industry, Force }
    private BuildingType buildingType;
    private int currentLevel;
    private Animator animator;
    private bool hasScored;

    public TransformEvent onClickBuilding = new();
    private SpriteRenderer sprite;
    private BoxCollider2D boxCollider;

    void Start()
    {
        sprite = GetComponent<SpriteRenderer>();
        boxCollider = GetComponent<BoxCollider2D>();
        animator = GetComponent<Animator>();

        UpdateBuilding();
        sprite.enabled = false;
        boxCollider.enabled = false;
        arrow.enabled = false;
    }

    void Update()
    {
        float z = transform.rotation.eulerAngles.z;
        if (Mathf.Abs(z - 120f) <= 0.1f)
        {
            UpdateBuilding();
        }
        
        if (!hasScored && sprite.enabled && Mathf.Abs(z - 240f) <= 0.1f)
        {
            hasScored = true;
            GameManager.Instance.ChangeResource(buildingType, 10);
            GameManager.lastBuildingType = buildingType;
            GameManager.lastBuildingLevel = currentLevel;
        }
    }

    void OnMouseOver()
    {
        if (GameManager.isPausing || PlayerMovement.isAttacking) return;

        switch (buildingType)
        {
            case BuildingType.Pop:
                sprite.sprite = popSelected[currentLevel];
                break;
            case BuildingType.Industry:
                sprite.sprite = industrySelected[currentLevel];
                break;
            case BuildingType.Force:
                sprite.sprite = forceSelected[currentLevel];
                break;
        }
    }

    void OnMouseExit()
    {
        switch (buildingType)
        {
            case BuildingType.Pop:
                sprite.sprite = popSprites[currentLevel];
                break;
            case BuildingType.Industry:
                sprite.sprite = industrySprites[currentLevel];
                break;
            case BuildingType.Force:
                sprite.sprite = forceSprites[currentLevel];
                break;
        }
    }

    void OnMouseDown()
    {
        if (GameManager.isPausing || PlayerMovement.isAttacking) return;

        if (AudioManager.Instance) AudioManager.Instance.PlaySelectAudio();
        
        onClickBuilding.Invoke(transform);
        PlayerMovement.hasTarget = true;
    }

    private void UpdateBuilding()
    {
        hasScored = false;
        sprite.enabled = true;
        boxCollider.enabled = true;

        buildingType = (BuildingType) Random.Range(0, 3);
        currentLevel = GetResourceLevel(buildingType);

        animator.enabled = false;
        animator.Play("idle", 0, 0f);

        switch (buildingType)
        {
            case BuildingType.Pop:
                sprite.sprite = popSprites[currentLevel];
                break;
            case BuildingType.Industry:
                sprite.sprite = industrySprites[currentLevel];
                break;
            case BuildingType.Force:
                sprite.sprite = forceSprites[currentLevel];
                break;
        }

        arrow.enabled = true;
        arrow.sprite = arrowSprites[(int)buildingType];
    }

    public void ProcessAttack()
    {
        boxCollider.enabled = false;

        animator.enabled = true;
        string animName = $"{buildingType.ToString().ToLower()}{currentLevel + 1}";
        animator.Play(animName, 0, 0f);

        GameManager.buildingCount += 1;
        GameManager.lastBuildingType = buildingType;
        GameManager.lastBuildingLevel = currentLevel;
    }

    public void EndAnimation()
    {
        if (AudioManager.Instance) AudioManager.Instance.PlayDestroyAudio();
        GameManager.Instance.ChangeResource(buildingType, -10);
        sprite.enabled = false;
        arrow.enabled = false;
    }

    private int GetResourceLevel(BuildingType type)
    {
        float value = 0f;

        switch (type)
        {
            case BuildingType.Pop: value = GameManager.Instance.pops; break;
            case BuildingType.Industry: value = GameManager.Instance.industry; break;
            case BuildingType.Force: value = GameManager.Instance.force; break;
        }

        if (value < 33f) return 0; // level1
        if (value < 67f) return 1; // level3
        return 2; // level3
    }
}