using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LocationManager : MonoBehaviour
{
    public static LocationManager instance;

    [SerializeField] private Transform _playerSpawnPoint, _enemySpawnPoint;

    public void Setup(GameObject enemy, GameObject player)
    {
        BrightenArena();

        var instantiatedPlayer = Instantiate(player);
        var instantiatedEnemy = Instantiate(enemy);

        instantiatedEnemy.transform.SetParent(transform);
        instantiatedPlayer.transform.SetParent(transform);

        instantiatedPlayer.transform.position = _playerSpawnPoint.position;
        instantiatedEnemy.transform.position = _enemySpawnPoint.position;
    }

    void BrightenArena()
    {
        Camera cam = GetComponentInChildren<Camera>(true);
        if (cam != null)
        {
            cam.backgroundColor = new Color(0.14f, 0.18f, 0.26f, 1f);
            GameObject lightGo = new GameObject("ArenaFillLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.rotation = Quaternion.Euler(25f, -15f, 0f);
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 0.35f;
            l.color = new Color(0.95f, 0.96f, 1f, 1f);
            l.cullingMask = cam.cullingMask;
        }
    }

    private void Awake()
    {
        instance = this;
    }
}
