using UnityEngine;

public class BuildingSpawner : MonoBehaviour
{
    [SerializeField] Transform planet;
    [SerializeField] GameObject buildingPrefab;
    [SerializeField] float angleStep = 30f;
    [SerializeField] float buildingHeightOffset = 0.0f;
    [SerializeField] float planetRadius;
    [SerializeField] PlayerMovement playerMovement;

    void Start()
    {
        SpawnBuildings();
    }

    private void SpawnBuildings()
    {
        float finalRadius = planetRadius + buildingHeightOffset;
        int numBuildings = Mathf.RoundToInt(360f / angleStep);

        for (int i = 0; i < numBuildings; i++)
        {
            float angle = i * angleStep;
            float rad = angle * Mathf.Deg2Rad;

            Vector3 offset = new Vector3(Mathf.Cos(rad), Mathf.Sin(rad)) * finalRadius;
            Vector3 worldPos = planet.position + offset;

            GameObject building = Instantiate(buildingPrefab, worldPos, Quaternion.identity);
            building.transform.SetParent(planet);
            building.GetComponent<Building>().onClickBuilding.AddListener(playerMovement.SetNewTarget);

            float lookAngle = angle + 90f;
            building.transform.rotation = Quaternion.Euler(0f, 0f, lookAngle);
        }
    }
}
