using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using UnityEngine;

public class salvarController : MonoBehaviour
{

    [SerializeField] private List<GameObject> salvar = new List<GameObject>();
    private habilidadesController controller;

    void Start()
    {
        controller = FindObjectOfType<habilidadesController>();
    }

    
    void Update()
    {
        
    }

    public void Cancelar()
    {
        int temp = controller.PassaOndeEsta();
        if(temp == 1)
        {
            controller.SaiCriaMagia();
        }
        else
        {
            controller.SaiCriaHabilidade();
        }
    }


    public void Salvar()
    {
        string[] texto = new string[6];
        texto[0] = salvar[0].GetComponent<Text>().text;
        texto[1] = salvar[1].GetComponent<Text>().text;
        texto[2] = salvar[2].GetComponent<Text>().text;
        texto[3] = salvar[3].GetComponent<Text>().text;
        texto[4] = salvar[4].GetComponent<Text>().text;
        texto[5] = salvar[5].GetComponent<Text>().text;
        controller.SalvaMagia(texto);
        controller.SaiCriaMagia();
    }

    public void Salvar0()
    {
        string[] texto = new string[2];
        texto[0] = salvar[0].GetComponent<Text>().text;
        texto[1] = salvar[1].GetComponent<Text>().text;
        controller.SalvaHabilidade(texto);
        controller.SaiCriaHabilidade();
    }
}
