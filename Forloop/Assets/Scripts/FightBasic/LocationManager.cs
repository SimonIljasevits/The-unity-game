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
            cam.backgroundColor = new Color(0.42f, 0.58f, 0.78f, 1f);
            GameObject lightGo = new GameObject("ArenaFillLight");
            lightGo.transform.SetParent(transform, false);
            lightGo.transform.rotation = Quaternion.Euler(25f, -15f, 0f);
            Light l = lightGo.AddComponent<Light>();
            l.type = LightType.Directional;
            l.intensity = 1.6f;
            l.color = new Color(1f, 0.98f, 0.94f, 1f);
            l.cullingMask = cam.cullingMask;
        }

        // Disable dark post-processing volume in 2D arena if present
        Transform vol = transform.Find("Fight Volume");
        if (vol != null)
            vol.gameObject.SetActive(false);
    }

    private void Awake()
    {
        instance = this;
    }
}
