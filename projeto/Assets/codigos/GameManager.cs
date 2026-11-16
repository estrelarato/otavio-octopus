using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [Header("Configuração dos Robôs (Arraste os 5 RoboData)")]
    public RoboData[] listaRobos;
    public RoboData roboEscolhidoP1;
    public RoboData roboEscolhidoP2;

    [Header("Placar de Rounds (Melhor de 3)")]
    public int roundsP1 = 0;
    public int roundsP2 = 0;
    public int jogadorVencedor = 0;
    public RoboData roboVencedor;

    [Header("Moedas na Partida Atual")]
    public int p1Moedas = 0;
    public int p2Moedas = 0;

    private bool roundFinalizado = false;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (SceneManager.GetActiveScene().name == "_Boot")
        {
            RequestSceneChange("Splash");
        }
    }

    public void RequestSceneChange(string nomeDaCena)
    {
        StartCoroutine(CarregarCenasProcesso(nomeDaCena));
    }

    private IEnumerator CarregarCenasProcesso(string nomeDaCena)
    {
        roundFinalizado = false;
        p1Moedas = 0;
        p2Moedas = 0;

        AsyncOperation opGameplay = SceneManager.LoadSceneAsync(nomeDaCena, LoadSceneMode.Single);
        while (!opGameplay.isDone)
        {
            yield return null;
        }

        if (nomeDaCena == "Jogo")
        {
            AsyncOperation opGUI = SceneManager.LoadSceneAsync("GUI", LoadSceneMode.Additive);
            while (!opGUI.isDone)
            {
                yield return null;
            }
            PlayerObserverManager.NotifyRoundsUpdated(roundsP1, roundsP2);
        }
    }

    public void RegistrarMoeda(int playerIndex)
    {
        if (playerIndex == 0) p1Moedas++;
        else if (playerIndex == 1) p2Moedas++;

        PlayerObserverManager.NotifyMoedaCollected(playerIndex);
    }

    public void RegistrarQueda(int playerIndexQueCaiu)
    {
        if (roundFinalizado) return;
        roundFinalizado = true;

        if (playerIndexQueCaiu == 0)
            roundsP2++;
        else
            roundsP1++;

        PlayerObserverManager.NotifyRoundsUpdated(roundsP1, roundsP2);

        if (roundsP1 >= 2)
        {
            FinalizarPartida(1, roboEscolhidoP1);
        }
        else if (roundsP2 >= 2)
        {
            FinalizarPartida(2, roboEscolhidoP2);
        }
        else
        {
            StartCoroutine(ProximoRoundDelay());
        }
    }

    private IEnumerator ProximoRoundDelay()
    {
        yield return new WaitForSeconds(1.5f);
        RequestSceneChange("Jogo");
    }

    private void FinalizarPartida(int vencedor, RoboData robo)
    {
        jogadorVencedor = vencedor;
        roboVencedor = robo;
        roundsP1 = 0;
        roundsP2 = 0;
        RequestSceneChange("Vitoria");
    }

    public void AllocatePlayerInput(PlayerInput player)
    {
        if (player == null) return;
        player.SwitchCurrentActionMap("Player");
    }
}