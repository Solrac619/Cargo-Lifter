using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class VictoryManager : MonoBehaviour
{
    [Header("UI de Victoria")]
    public GameObject winPanel;

    [Header("Referencias de la Nave y Carga")]
    public ShipController shipController;
    public Rigidbody2D shipRb;
    public Rigidbody2D cargoRb;

    private bool victoryTriggered = false;

    public async void TriggerVictory()
    {
        if (victoryTriggered) return;
        victoryTriggered = true;

        Debug.Log("Victoria completa.");

        if (winPanel != null)
            winPanel.SetActive(true);

        if (shipController != null)
            shipController.enabled = false;

        shipRb.linearVelocity = Vector2.zero;
        cargoRb.linearVelocity = Vector2.zero;

        shipRb.gravityScale = 0;
        cargoRb.gravityScale = 0;

        await Awaitable.WaitForSecondsAsync(2f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
