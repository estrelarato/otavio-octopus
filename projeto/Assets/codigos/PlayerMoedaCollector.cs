using UnityEngine;
using StarterAssets;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class PlayerMoedaCollector : MonoBehaviour
{
    public int playerIndex = -1;

    [Header("Aumento de Velocidade (Moedas)")]
    [SerializeField] private float incrementoVelocidade = 0.5f;
    [SerializeField] private float velocidadeMaxima = 14.0f;

    private ThirdPersonController controller;
    private RoboCombate roboCombate;
    private HashSet<GameObject> objetosProcessados = new HashSet<GameObject>();

    private void Awake()
    {
        controller = GetComponent<ThirdPersonController>();
        roboCombate = GetComponent<RoboCombate>();
        ObterPlayerIndex();
    }

    private void ObterPlayerIndex()
    {
        if (playerIndex < 0)
        {
            PlayerInput pInput = GetComponent<PlayerInput>();
            if (pInput != null)
            {
                playerIndex = pInput.playerIndex;
            }
        }
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        ProcessarColeta(hit.gameObject);
    }

    private void OnTriggerEnter(Collider other)
    {
        ProcessarColeta(other.gameObject);
    }

    private void ProcessarColeta(GameObject item)
    {
        if (item == null || objetosProcessados.Contains(item)) return;

        ObterPlayerIndex();
        int idx = playerIndex >= 0 ? playerIndex : 0;

        if (item.CompareTag("Moeda"))
        {
            objetosProcessados.Add(item);

            AumentarVelocidade();

            if (roboCombate != null)
            {
                roboCombate.AdicionarMoeda();
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.RegistrarMoeda(idx);
            }
            else
            {
                PlayerObserverManager.NotifyMoedaCollected(idx);
            }

            Destroy(item);
        }
    }

    private void AumentarVelocidade()
    {
        if (controller != null)
        {
            controller.MoveSpeed = Mathf.Min(controller.MoveSpeed + incrementoVelocidade, velocidadeMaxima);
            controller.SprintSpeed = Mathf.Min(controller.SprintSpeed + incrementoVelocidade, velocidadeMaxima * 1.4f);
        }
    }
}