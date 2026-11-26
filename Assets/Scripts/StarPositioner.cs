using UnityEngine;

public class StarPositioner : MonoBehaviour
{
    public float planetRadius = 15.8f;
    public int numberOfStars = 20;
    public float heightOffset = 0.5f;

    void Start()
    {
        // Принудительно 20
        numberOfStars = 20;

        // Удаляю старые звезды
        GameObject[] existingStars = GameObject.FindGameObjectsWithTag("Star");
        foreach (GameObject star in existingStars)
        {
            Destroy(star);
        }

        float goldenRatio = (1 + Mathf.Sqrt(5)) / 2;

        for (int i = 0; i < numberOfStars; i++)
        {
            float inclination = Mathf.Acos(1 - 2 * (i + 0.5f) / numberOfStars);
            float azimuth = 2 * Mathf.PI * i / goldenRatio;

            float x = Mathf.Sin(inclination) * Mathf.Cos(azimuth);
            float y = Mathf.Sin(inclination) * Mathf.Sin(azimuth);
            float z = Mathf.Cos(inclination);

            Vector3 randomDirection = new Vector3(x, y, z);
            Vector3 spawnPosition = randomDirection * (planetRadius + heightOffset);

            GameObject newStar = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            newStar.name = "GeneratedStar_" + i;

            newStar.tag = "Star";
            SphereCollider col = newStar.GetComponent<SphereCollider>();
            col.isTrigger = true;

            newStar.transform.position = spawnPosition;
            newStar.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f);

            Renderer rend = newStar.GetComponent<Renderer>();
            rend.material = new Material(Shader.Find("Standard"));
            rend.material.color = Color.yellow;
        }
    }
}