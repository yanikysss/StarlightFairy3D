using UnityEngine;
using System.Collections.Generic;

public class StarPositioner : MonoBehaviour
{
    public float planetRadius = 15.8f;
    public int numberOfStars = 20;
    public float heightOffset = 0.5f; // Высота над поверхностью

    void Start()
    {
        // Удаляем старые звезды
        GameObject[] existingStars = GameObject.FindGameObjectsWithTag("Star");
        foreach (GameObject star in existingStars)
        {
            Destroy(star);
        }

        List<Vector3> usedPositions = new List<Vector3>();

        for (int i = 0; i < numberOfStars; i++)
        {
            Vector3 spawnPosition = Vector3.zero;
            bool validPosition = false;
            int attempts = 0;

            // Пытаемся найти хорошую точку (не слишком близко к другим)
            while (!validPosition && attempts < 100)
            {
                Vector3 randomDirection = Random.onUnitSphere;
                spawnPosition = randomDirection * (planetRadius + heightOffset);

                validPosition = true;
                // Проверяем, чтобы не было ближе 4 метров к другим звездам
                foreach (Vector3 pos in usedPositions)
                {
                    if (Vector3.Distance(spawnPosition, pos) < 4f)
                    {
                        validPosition = false;
                        break;
                    }
                }
                attempts++;
            }

            usedPositions.Add(spawnPosition);

            // Создаем сферу
            GameObject newStar = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            newStar.name = "GeneratedStar";

            // Тег и триггер
            newStar.tag = "Star";
            SphereCollider col = newStar.GetComponent<SphereCollider>();
            col.isTrigger = true;

            // Настраиваем внешний вид
            newStar.transform.position = spawnPosition;
            newStar.transform.localScale = new Vector3(0.8f, 0.8f, 0.8f); // Чуть меньше размер

            // Делаем желтый материал
            Renderer rend = newStar.GetComponent<Renderer>();
            rend.material = new Material(Shader.Find("Standard"));
            rend.material.color = Color.yellow;
        }
    }
}