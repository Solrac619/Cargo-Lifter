using UnityEngine;
using UnityEngine.SceneManagement;
using System.Threading.Tasks;

public class CargoMonitor : MonoBehaviour
{
    public Transform ship;
    public float fallLimit = -50f;

    private Camera cam;
    private bool isRestarting = false;

    private void Start()
    {
        cam = Camera.main;
    }

    private void Update()
    {
        if (!isRestarting)
        {
            if (HasFallen())
            {
                RestartLevel();
            }

            if (IsOutOfCamera())
            {
                RestartLevel();
            }
        }
    }

    private bool HasFallen()
    {
        return transform.position.y < fallLimit;
    }

    private bool IsOutOfCamera()
    {
        Vector3 viewPos = cam.WorldToViewportPoint(transform.position);

        return viewPos.x < 0 || viewPos.x > 1 || viewPos.y < 0 || viewPos.y > 1;
    }

    private async void RestartLevel()
    {
        if (isRestarting) return;
        isRestarting = true;

        Debug.Log("DERROTA: La carga cayó o salió de cámara");

        await Awaitable.WaitForSecondsAsync(1.5f);

        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }
}
