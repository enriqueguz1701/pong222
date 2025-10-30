using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Salir : MonoBehaviour
{
    public void VolverMenu(InputAction.CallbackContext value)
    {
        if (value.started)
        {
            SceneManager.LoadScene("Inicio");
        }
    }
}
