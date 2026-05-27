using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class objHabilidadesController : MonoBehaviour
{
    public int posHabilidades;
    private habilidadesController com;
    void Start()
    {
        com = FindObjectOfType<habilidadesController>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void DeletaHabilidade()
    {
        com.CriaTelaDeleta(posHabilidades);
    }

    public void DeletaMagia()
    {
        com.CriaTelaDeleta(posHabilidades);
    }

    public void RevelaHabilidade()
    {
        com.RevelaHabilidade(posHabilidades);
    }

    public void RevelaMagia()
    {
        com.RevelaMagia(posHabilidades);
    }

    public void EscondeTudo()
    {
        com.EscondeTudo();
    }

    public void EXCLUIR()
    {
        if(com.PassaOndeEsta() == 1)
        {
            com.DeletaMagia();
        }
        else
        {
            com.DeletaHabilidade();
        }
    }

 

    public void CancelaExcluir()
    {
        com.CancelaDeletar();
    }
}
