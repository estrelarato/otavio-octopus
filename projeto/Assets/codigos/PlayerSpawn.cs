using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerSpawn : MonoBehaviour
{
    [SerializeField] private PlayerInputManager inputManager;
    [SerializeField] private Transform spawnPointP1;
    [SerializeField] private Transform spawnPointP2;

    private void Awake()
    {
        if (inputManager == null)
            inputManager = GetComponent<PlayerInputManager>();
    }

    private void Start()
    {
        InstanciarJogadores();
    }

    public void InstanciarJogadores()
    {
        if (inputManager == null || inputManager.playerPrefab == null) return;

        PlayerInput p1 = inputManager.JoinPlayer(
            playerIndex: 0,
            splitScreenIndex: -1,
            controlScheme: "KeyboardWASD",
            pairWithDevice: Keyboard.current
        );

        PlayerInput p2 = inputManager.JoinPlayer(
            playerIndex: 1,
            splitScreenIndex: -1,
            controlScheme: "KeyboardSetas",
            pairWithDevice: Keyboard.current
        );

        RoboData dataP1 = null;
        RoboData dataP2 = null;
        bool mesmoRobo = false;

        if (GameManager.Instance != null && GameManager.Instance.listaRobos.Length > 0)
        {
            dataP1 = GameManager.Instance.roboEscolhidoP1 != null
                ? GameManager.Instance.roboEscolhidoP1
                : GameManager.Instance.listaRobos[0];

            dataP2 = GameManager.Instance.roboEscolhidoP2 != null
                ? GameManager.Instance.roboEscolhidoP2
                : GameManager.Instance.listaRobos[0];

            mesmoRobo = (dataP1 == dataP2);
        }

        ConfigurarJogador(p1, 0, spawnPointP1, OutputChannels.Channel01, dataP1, false);
        ConfigurarJogador(p2, 1, spawnPointP2, OutputChannels.Channel02, dataP2, mesmoRobo);
    }

    private void ConfigurarJogador(PlayerInput player, int index, Transform spawn, OutputChannels channel, RoboData data, bool usarCorSecundaria)
    {
        if (player == null) return;

        if (spawn != null)
        {
            player.transform.position = spawn.position;
            player.transform.rotation = spawn.rotation;
        }

        PlayerMoedaCollector collector = player.GetComponent<PlayerMoedaCollector>();
        if (collector != null)
        {
            collector.playerIndex = index;
        }

        RoboCombate combate = player.GetComponent<RoboCombate>();
        if (combate != null && data != null)
        {
            combate.AplicarConfiguracaoRobo(data, index, usarCorSecundaria);
        }

        if (GameManager.Instance != null)
        {
            GameManager.Instance.AllocatePlayerInput(player);
        }

        CinemachineCamera vcam = player.GetComponentInChildren<CinemachineCamera>();
        if (vcam != null)
        {
            vcam.OutputChannel = channel;
        }

        CinemachineBrain brain = player.GetComponentInChildren<CinemachineBrain>();
        if (brain != null)
        {
            brain.ChannelMask = channel;
        }
    }
}