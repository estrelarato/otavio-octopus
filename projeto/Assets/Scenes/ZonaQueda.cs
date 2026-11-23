using UnityEngine;

public class ZonaQueda : MonoBehaviour
{
    private bool roundFinalizado = false;

    private void OnTriggerEnter(Collider other)
    {
        if (roundFinalizado) return;

        RoboCombate robo = other.GetComponentInParent<RoboCombate>();

        if (robo != null)
        {
            roundFinalizado = true;

            Debug.Log($"[ZonaQueda] Robô {robo.playerIndex + 1} (index {robo.playerIndex}) caiu!");

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegistrarQueda(robo.playerIndex);
            }
            else
            {
                Debug.LogError("[ZonaQueda] GameManager.Instance não encontrado! Inicie pela cena _Boot.");
            }
        }
    }
}