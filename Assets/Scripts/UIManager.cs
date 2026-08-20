using TMPro;
using UnityEngine;
using UnityEngine.Rendering;

public class UIManager : MonoBehaviour
{
    [SerializeField] Transform healthBar;
    [SerializeField] PlayerController player;
    [SerializeField] TextMeshProUGUI collectableAmountText;
    [SerializeField] public GameObject pausePanel;
    [SerializeField] public GameObject winPanel;
    [SerializeField] public GameObject losePanel;

    private void Update()
    {
        UpdateHealtBarInfo();

    }
    private void UpdateHealtBarInfo()
    {
        float percent = player.currentHP / player.maxHP;
        healthBar.localScale = new Vector3(percent, 1, 1);

    }

    public void UpdateCollectables()
    {

        collectableAmountText.text = player.collectableAmount.ToString();
    }
}

