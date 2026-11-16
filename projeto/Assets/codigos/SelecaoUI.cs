using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class SelecaoUI : MonoBehaviour
{
    [Header("UI - Jogador 1")]
    [SerializeField] private TextMeshProUGUI nomeRoboP1;
    [SerializeField] private TextMeshProUGUI statusRoboP1;
    [SerializeField] private Button btnConfirmarP1;

    [Header("UI - Jogador 2")]
    [SerializeField] private TextMeshProUGUI nomeRoboP2;
    [SerializeField] private TextMeshProUGUI statusRoboP2;
    [SerializeField] private Button btnConfirmarP2;

    private int indexP1 = 0;
    private int indexP2 = 0;
    private bool p1Pronto = false;
    private bool p2Pronto = false;

    private void Start()
    {
        AtualizarTela();
    }

    public void TrocarRoboP1(int direcao)
    {
        if (p1Pronto || GameManager.Instance == null) return;

        int total = GameManager.Instance.listaRobos.Length;
        indexP1 = (indexP1 + direcao + total) % total;
        AtualizarTela();
    }

    public void TrocarRoboP2(int direcao)
    {
        if (p2Pronto || GameManager.Instance == null) return;

        int total = GameManager.Instance.listaRobos.Length;
        indexP2 = (indexP2 + direcao + total) % total;
        AtualizarTela();
    }

    public void ConfirmarP1()
    {
        if (GameManager.Instance == null) return;

        p1Pronto = true;
        btnConfirmarP1.interactable = false;
        GameManager.Instance.roboEscolhidoP1 = GameManager.Instance.listaRobos[indexP1];
        TentarIniciarJogo();
    }

    public void ConfirmarP2()
    {
        if (GameManager.Instance == null) return;

        p2Pronto = true;
        btnConfirmarP2.interactable = false;
        GameManager.Instance.roboEscolhidoP2 = GameManager.Instance.listaRobos[indexP2];
        TentarIniciarJogo();
    }

    private void TentarIniciarJogo()
    {
        if (p1Pronto && p2Pronto)
        {
            GameManager.Instance.roundsP1 = 0;
            GameManager.Instance.roundsP2 = 0;
            GameManager.Instance.RequestSceneChange("Jogo");
        }
    }

    private void AtualizarTela()
    {
        if (GameManager.Instance == null || GameManager.Instance.listaRobos.Length == 0) return;

        RoboData r1 = GameManager.Instance.listaRobos[indexP1];
        nomeRoboP1.text = r1.nomeRobo;
        statusRoboP1.text = $"Velocidade: {r1.velocidadeInicial}\nForça: {r1.forcaEmpurraoBase}\nTamanho: {r1.escala}x";

        RoboData r2 = GameManager.Instance.listaRobos[indexP2];
        nomeRoboP2.text = r2.nomeRobo;
        statusRoboP2.text = $"Velocidade: {r2.velocidadeInicial}\nForça: {r2.forcaEmpurraoBase}\nTamanho: {r2.escala}x";
    }
}