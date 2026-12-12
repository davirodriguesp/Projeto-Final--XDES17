using UnityEngine;
using System.Collections;
using UnityEngine.Tilemaps;

public class BlinkerHard : MonoBehaviour
{
    public TilemapRenderer tilemapPreto;
    public float tempoVisivel = 2f;
    public float tempoEscuro = 1f;

    void OnEnable()
    {
        StartCoroutine(Loop());
    }

    void OnDisable()
    {
        // garante que o preto não fique ligado se o HardMode for desativado
        tilemapPreto.enabled = false;
    }

    private IEnumerator Loop()
    {
        while (true)
        {
            tilemapPreto.enabled = false;
            yield return new WaitForSeconds(tempoVisivel);

            tilemapPreto.enabled = true;
            yield return new WaitForSeconds(tempoEscuro);
        }
    }
}