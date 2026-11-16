using UnityEngine;

[CreateAssetMenu(fileName = "NovoRobo", menuName = "GuerraDeRobos/RoboData")]
public class RoboData : ScriptableObject
{
    public string nomeRobo;
    public GameObject modeloVisualPrefab;
    public Material corPrimaria;
    public Material corSecundaria;

    [Header("Status Balanceados")]
    public float escala = 1f;
    public float velocidadeInicial = 5f;
    public float forcaEmpurraoBase = 15f;
    public float alcanceEmpurrao = 3f;
    public float tempoRecargaEmpurrao = 3f;
}