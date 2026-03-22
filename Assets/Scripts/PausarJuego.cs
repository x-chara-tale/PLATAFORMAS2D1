using UnityEngine;

public class PausarJuego : MonoBehaviour
{
    public GameObject MenuPause;
    public bool juegoPausado = false;
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            if (juegoPausado)
            {
                Reanudar();
            }
            else
            {
                Pausar();
            }
        }
    }

    public void Reanudar()
    {
        MenuPause.SetActive(false);
        Time.timeScale = 1;
        juegoPausado = false;
    }

    public void Pausar()
    {
        MenuPause.SetActive(true);
        Time.timeScale = 0;
        juegoPausado = true;
    }
}
