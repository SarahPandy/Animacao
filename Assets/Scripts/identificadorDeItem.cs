using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class identificadorDeItem : MonoBehaviour
{
    private bool item = false;
    private bool musica = false;

    public TextMeshProUGUI textoItem;
    public TextMeshProUGUI textoMusica;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textoItem.enabled = false;
        textoMusica.enabled = false;
    }

    // Update is called once per frame
    void Update()
    {
        int layer = LayerMask.GetMask("Ignore Raycast");
        Vector2 posicaoMouse = Mouse.current.position.ReadValue();
        Ray raio = Camera.main.ScreenPointToRay(posicaoMouse);
        if (Physics.Raycast(raio, out RaycastHit hit, 1150, ~layer))
        {
            if (hit.collider.CompareTag("Item") && item)
            {
                textoItem.enabled = true;
                if(Mouse.current.leftButton.wasPressedThisFrame)
                {
                    hit.collider.gameObject.SetActive(false);
                    Debug.Log("Clicou no item");
                }
            }

            if (!hit.collider.CompareTag("Item") && item)
            {
                textoItem.enabled = false;
            }
            Debug.DrawLine(raio.origin, hit.point, Color.red, 1f);

        }
        if (item && Keyboard.current.eKey.wasPressedThisFrame)
        {
            GameObject objeto = GameObject.FindGameObjectWithTag("Item");

            if (objeto != null)
            {
                objeto.SetActive(false);
            }
        }
    }
    public void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("ItemArea"))
        {
            item = true;
        } 
        if (other.CompareTag("areaMusica"))
        {
            musica = true;
            textoMusica.enabled = true;
        }
    }
    public void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("ItemArea"))
        {
            item = false;
            textoItem.enabled = false;
        }
        if (other.CompareTag("areaMusica"))
        {
            musica = false;
            textoMusica.enabled = false;
        }
    }
}
