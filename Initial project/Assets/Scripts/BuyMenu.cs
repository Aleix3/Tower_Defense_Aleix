using TMPro;
using UnityEngine;

public class BuyMenu : MonoBehaviour
{
    public GameObject canvas;
    private int basicTurretLevel = 0;
    public GameObject[] turretPrefabs;
    public TextMeshProUGUI text;
    void Start()
    {
        canvas.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            if (canvas.activeSelf)
            {
                canvas.SetActive(false);
                Time.timeScale = 1f;
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            else
            {
                canvas.SetActive(true);
                Time.timeScale = 0f;
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
    }

    public void BuyTurret()
    {
        for (int i = 0; i < turretPrefabs.Length; i++)
        {
            if(i == basicTurretLevel)
            {
                turretPrefabs[i].SetActive(true);
            }
            else
            {
                turretPrefabs[i].SetActive(false);
            }
        }
        if(basicTurretLevel < turretPrefabs.Length - 1)
        {
            basicTurretLevel++;
            text.text = "Torreta NV" + (basicTurretLevel + 1);
        }
        else
        {
            text.text = "No mas niveles";
        }
        
    }
}
