using UnityEngine;
using UnityEngine.InputSystem;
using StarterAssets;

public class RoboCombate : MonoBehaviour
{
    public int playerIndex;
    public RoboData roboData;
    public Transform pontoVisual;

    private CharacterController charController;
    private ThirdPersonController tpc;
    private Vector3 impactoExterno = Vector3.zero;

    private float cooldownTimer;
    private int moedasAtuais = 0;

    private void Awake()
    {
        charController = GetComponent<CharacterController>();
        tpc = GetComponent<ThirdPersonController>();
    }

    public void AplicarConfiguracaoRobo(RoboData data, int index, bool usarCorSecundaria)
    {
        roboData = data;
        playerIndex = index;
        cooldownTimer = data.tempoRecargaEmpurrao;

        transform.localScale = Vector3.one * data.escala;
        if (tpc != null)
        {
            tpc.MoveSpeed = data.velocidadeInicial;
            tpc.SprintSpeed = data.velocidadeInicial * 1.3f;
        }

        Renderer rend = GetComponentInChildren<Renderer>();
        if (data.modeloVisualPrefab != null && pontoVisual != null)
        {
            foreach (Transform child in pontoVisual) Destroy(child.gameObject);
            GameObject visual = Instantiate(data.modeloVisualPrefab, pontoVisual);
            rend = visual.GetComponentInChildren<Renderer>();
        }

        if (rend != null)
        {
            Material matEscolhido = usarCorSecundaria ? data.corSecundaria : data.corPrimaria;
            if (matEscolhido != null)
                rend.material = matEscolhido;
        }

        PlayerObserverManager.NotifyCooldownChanged(playerIndex, 1f);
    }

    private void Update()
    {
        if (roboData == null) return;

        if (cooldownTimer < roboData.tempoRecargaEmpurrao)
        {
            cooldownTimer += Time.deltaTime;
            float porcentagem = Mathf.Clamp01(cooldownTimer / roboData.tempoRecargaEmpurrao);
            PlayerObserverManager.NotifyCooldownChanged(playerIndex, porcentagem);
        }

        if (impactoExterno.magnitude > 0.2f)
        {
            charController.Move(impactoExterno * Time.deltaTime);
            impactoExterno = Vector3.Lerp(impactoExterno, Vector3.zero, 4f * Time.deltaTime);
        }
    }

    public void OnPush(InputAction.CallbackContext context)
    {
        if (!context.performed || roboData == null) return;
        if (cooldownTimer < roboData.tempoRecargaEmpurrao) return;

        cooldownTimer = 0f;
        PlayerObserverManager.NotifyCooldownChanged(playerIndex, 0f);

        Collider[] hits = Physics.OverlapSphere(transform.position, roboData.alcanceEmpurrao);
        foreach (var hit in hits)
        {
            if (hit.gameObject == gameObject) continue;

            if (hit.TryGetComponent(out RoboCombate inimigo))
            {
                float distancia = Vector3.Distance(transform.position, inimigo.transform.position);
                float multiplicadorDistancia = Mathf.Lerp(1.5f, 0.5f, distancia / roboData.alcanceEmpurrao);
                float bonusMoedas = moedasAtuais * 1.5f;
                float forcaFinal = (roboData.forcaEmpurraoBase + bonusMoedas) * multiplicadorDistancia;

                Vector3 direcaoArco = (transform.forward + Vector3.up * 0.7f).normalized;
                inimigo.ReceberEmpurrao(direcaoArco * forcaFinal);
            }
        }
    }

    public void ReceberEmpurrao(Vector3 forca)
    {
        impactoExterno = forca;
    }

    public void AdicionarMoeda()
    {
        moedasAtuais++;
    }
}