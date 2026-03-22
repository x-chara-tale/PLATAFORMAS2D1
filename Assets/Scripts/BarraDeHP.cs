using UnityEngine;
using UnityEngine.UI;

public class BarraDeHP : MonoBehaviour
{
    public Image RellenoDeVida;
    private Player player;
    private float HPmax;
    
    void Start()
    {
        player = GameObject.Find("Player").GetComponent<Player>();
        HPmax = player.vida;
    }

   
    void Update()
    {
        RellenoDeVida.fillAmount = player.vida / HPmax;
    }
}
