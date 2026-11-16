using UnityEngine;
using TMPro;

public class VitoriaUI : MonoBehaviour
{
    public TextMeshProUGUI textoVencedor;
    public TextMeshProUGUI textoRoboVencedor;

    private void Start()
    {
        if (GameManager.Instance != null)
        {
            textoVencedor.text = $"JOGADOR {GameManager.Instance.jogadorVencedor} VENCEU!";
            if (GameManager.Instance.roboVencedor != null)
            {
                textoRoboVencedor.text = $"Robô: {GameManager.Instance.roboVencedor.nomeRobo}";
            }
        }
    }
}