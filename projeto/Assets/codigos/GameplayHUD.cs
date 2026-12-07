using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameplayHUD : MonoBehaviour
{
    public Image barraCooldownP1;
    public Image barraCooldownP2;
    public TextMeshProUGUI textoRoundsP1;
    public TextMeshProUGUI textoRoundsP2;

    private void OnEnable()
    {
        PlayerObserverManager.OnCooldownChanged += AtualizarCooldown;
        PlayerObserverManager.OnRoundsUpdated += AtualizarRounds;
    }

    private void OnDisable()
    {
        PlayerObserverManager.OnCooldownChanged -= AtualizarCooldown;
        PlayerObserverManager.OnRoundsUpdated -= AtualizarRounds;
    }

    private void Update()
    {
        if (GameManager.Instance != null)
        {
            AtualizarRounds(GameManager.Instance.roundsP1, GameManager.Instance.roundsP2);
        }
    }

    private void AtualizarCooldown(int playerIndex, float progresso)
    {
        if (playerIndex == 0 && barraCooldownP1 != null) barraCooldownP1.fillAmount = progresso;
        if (playerIndex == 1 && barraCooldownP2 != null) barraCooldownP2.fillAmount = progresso;
    }

    private void AtualizarRounds(int r1, int r2)
    {
        if (textoRoundsP1 != null) textoRoundsP1.text = $"Rounds P1: {r1}/2";
        if (textoRoundsP2 != null) textoRoundsP2.text = $"Rounds P2: {r2}/2";
    }
}