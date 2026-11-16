using TMPro;
using UnityEngine;

public class ControladorCoin : MonoBehaviour
{
    [Header("Configuração do Jogador")]
    [Tooltip("0 para Player 1 | 1 para Player 2")]
    [SerializeField] private int targetPlayerIndex = 0;

    [Header("Referência de Texto")]
    [SerializeField] private TextMeshProUGUI coinText;

    private void OnEnable()
    {
        PlayerObserverManager.OnMoedaCollected += UpdateCoinText;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnMoedaCollected -= UpdateCoinText;
    }

    private void Start()
    {
        AtualizarTexto(0);
    }

    private void UpdateCoinText(int playerQueColetou)
    {
        if (playerQueColetou != targetPlayerIndex) return;

        if (GameManager.Instance != null)
        {
            int moedasJogador = (targetPlayerIndex == 0) ? GameManager.Instance.p1Moedas : GameManager.Instance.p2Moedas;
            AtualizarTexto(moedasJogador);
        }
    }

    private void AtualizarTexto(int valor)
    {
        if (coinText != null)
        {
            coinText.text = "Moedas: " + valor;
        }
    }
}