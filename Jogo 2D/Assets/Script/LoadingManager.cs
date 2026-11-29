using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class LoadingManegar : MonoBehaviour
{
    [SerializeField] private float tempoDeEspera = 0.7f;

    private void Awake()
    {
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        StartCoroutine(CarregarCena());
    }

    IEnumerator CarregarCena()
    {
        // Aguarda um frame antes de carregar
        yield return null;

        SceneManager.LoadScene(SceneTransitionData.proximaCena);

        // Aguarda a nova cena terminar de inicializar
        yield return null;

        // Aguarda a atualização da câmara
        yield return new WaitForEndOfFrame();

        // Dá tempo à Cinemachine para estabilizar
        yield return new WaitForSecondsRealtime(tempoDeEspera);

        // Retira o ecrã preto
        Destroy(gameObject);
    }
}
