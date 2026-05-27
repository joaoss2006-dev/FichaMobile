using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using System.IO;


public class habilidadesController : MonoBehaviour
{

    public class Magia
    {
        public string nome;
        public int nivel;
        public int tempoConjuracao;
        public float alcanceMetros;
        public string duracao;
        public string descricao;

    }

    public class Habilidade
    {
        public string nome;
        public string descricao;
    }

    [SerializeField] private Transform canva;
    [SerializeField] private Transform mascara;
    [SerializeField] private GameObject padrao;
    [SerializeField] private GameObject criandoMagia;
    [SerializeField] private GameObject CriandoHabilidade;
    [SerializeField] private GameObject layoutHabilidade;
    [SerializeField] private GameObject layoutMagia;
    [SerializeField] private GameObject habilidadeAberta;
    [SerializeField] private GameObject magiaAberta;
    [SerializeField] private GameObject objGarantia;
    [SerializeField] private GameObject madeiraEmCima;
    [SerializeField] private Text[] textos;
    private GameObject garantia;
    private GameObject criaMagia;
    private GameObject criaHabilidade;
    private string caminhoArquivoMagias;
    private string caminhoArquivoAtivas;
    private string caminhoArquivoPassivas;
    private List<Magia> magias = new List<Magia>();
    private List<Habilidade> habilidadesAtivas = new List<Habilidade>();
    private List<Habilidade> habilidadesPassivas = new List<Habilidade>();
    private string[] linhasMag;
    private string[] linhasAtivas;
    private string[] linhasPassivas;
    private int quantasMagias;
    private int quantasAtivas;
    private int quantasPassivas;
    private int ondeEsta = 0;

    private float controlaRolagem = 0f;
    private bool seHabilidadeAberta = false;
    private bool seMagiaAberta = false;

    private Vector2 posMouse;
    private int qualExcluir;
    private float diferenca;

    private List<GameObject> objAparecendo = new List<GameObject>();

    private void MudaMadeira(bool qual)
    {
        madeiraEmCima.SetActive(qual);
    }

    private void Awake()
    {
        caminhoArquivoMagias = Path.Combine(Application.persistentDataPath, "magias_RPG_DeD0.txt");
        caminhoArquivoAtivas = Path.Combine(Application.persistentDataPath, "ativas_RPG_DeD0.txt");
        caminhoArquivoPassivas = Path.Combine(Application.persistentDataPath, "passivas_RPG_DeD0.txt");

        if (File.Exists(caminhoArquivoAtivas))
        {
            linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);

            int.TryParse(linhasAtivas[0], out quantasAtivas);
            for (int i = 0; i < quantasAtivas; i++)
            {
                int qual = i * 2;
                Habilidade hab = new Habilidade();
                {
                    hab.nome = linhasAtivas[qual + 1];
                    hab.descricao = linhasAtivas[qual + 2];

                }
                habilidadesAtivas.Add(hab);
            }
        }
        else
        {
            quantasAtivas = 0;
            List<string> temp = new List<string>();
            temp.Add("0");
            File.WriteAllLines(caminhoArquivoAtivas, temp);
            linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);
        }

        if (File.Exists(caminhoArquivoPassivas))
        {
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);

            int.TryParse(linhasPassivas[0], out quantasPassivas);
            for (int i = 0; i < quantasPassivas; i++)
            {
                int qual = i * 2;
                Habilidade hab = new Habilidade();
                {
                    hab.nome = linhasPassivas[qual + 1];
                    hab.descricao = linhasPassivas[qual + 2];

                }
                habilidadesPassivas.Add(hab);
            }
        }
        else
        {
            quantasPassivas = 0;
            List<string> temp = new List<string>();
            temp.Add("0");
            File.WriteAllLines(caminhoArquivoPassivas, temp);
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
        }

        if (File.Exists(caminhoArquivoMagias))
        {
            linhasMag = File.ReadAllLines(caminhoArquivoMagias);
            int.TryParse(linhasMag[0], out quantasMagias);
            for (int i = 0; i < quantasMagias; i++)
            {
                int qual = i * 6;
                Magia mag = new Magia();
                {
                    mag.nome = linhasMag[qual + 1];
                    int.TryParse(linhasMag[qual + 2], out mag.nivel);
                    int.TryParse(linhasMag[qual + 3], out mag.tempoConjuracao);
                    float.TryParse(linhasMag[qual + 4], out mag.alcanceMetros);
                    mag.duracao = linhasMag[qual + 5];
                    mag.descricao = linhasMag[qual + 6];

                }
                magias.Add(mag);
            }
        }
        else
        {
            quantasMagias = 0;
            List<string> temp = new List<string>();
            temp.Add("0");
            File.WriteAllLines(caminhoArquivoMagias, temp);
            linhasMag = File.ReadAllLines(caminhoArquivoMagias);
        }
    }

    void Start()
    {
        textos[0].color = new Color(0.3283019f, 0, 0.04686237f, 255);
        CriaObjAtivas();
    }

    private void Update()
    {
        PegaDiferencaMouse();
        RolandoTela();
    }

    private void RolandoTela()
    {
        int qual = 0;
        if (ondeEsta == 0) { qual = quantasAtivas; }
        if (ondeEsta == 1) { qual = quantasMagias; }
        if (ondeEsta == 2) { qual = quantasPassivas; }
        int quantas = 0;
        if ((Screen.width == 1080 && Screen.height == 1920) || (Screen.width == 720 && Screen.height == 1600))
        {
            quantas = qual - 9;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            quantas = qual - 10;
        }
        int adicional = 0;
        int multiplicador = 0;
        if (Screen.width == 1080 && Screen.height == 1920)
        {
            if (seHabilidadeAberta && qual >= 8) { adicional = 360; }
            if (seMagiaAberta && qual >= 8) { adicional = 350; }
            multiplicador = -150;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            if (seHabilidadeAberta && qual >= 9) { adicional = 500; }
            if (seMagiaAberta && qual >= 9) { adicional = 490; }
            multiplicador = -150;
            adicional -= 100;
        }
        else if (Screen.width == 720 && Screen.height == 1600)
        {
            if (seHabilidadeAberta && qual >= 8) { adicional = 360; }
            if (seMagiaAberta && qual >= 8) { adicional = 350; }
            multiplicador = -113;
        }
        if (quantas < 0) { quantas = 0; }
        if ((controlaRolagem <= (quantas * multiplicador) - adicional && diferenca > 0) || (controlaRolagem >= 0 && diferenca < 0)) { }
        else
        {
            mascara.gameObject.GetComponent<RectTransform>().offsetMax = new Vector2(mascara.gameObject.GetComponent<RectTransform>().offsetMax.x, mascara.gameObject.GetComponent<RectTransform>().offsetMax.y + diferenca * 20);
            mascara.gameObject.GetComponent<RectTransform>().offsetMin = new Vector2(mascara.gameObject.GetComponent<RectTransform>().offsetMin.x, mascara.gameObject.GetComponent<RectTransform>().offsetMin.y + diferenca * 20);
            controlaRolagem -= diferenca * 20;
        }

        if (diferenca > 0 && !Input.GetMouseButton(0))
        {
            diferenca -= 0.04f * Time.deltaTime;
        }
        if (diferenca < 0 && !Input.GetMouseButton(0))
        {
            diferenca += 0.04f * Time.deltaTime;
        }
        if (diferenca > -0.001f && diferenca < 0.001f && diferenca != 0)
        {
            diferenca = 0;
        }

    }

    private void ResetaRolagem()
    {
        mascara.gameObject.GetComponent<RectTransform>().offsetMax = new Vector2(mascara.gameObject.GetComponent<RectTransform>().offsetMax.x, mascara.gameObject.GetComponent<RectTransform>().offsetMax.y + controlaRolagem);
        mascara.gameObject.GetComponent<RectTransform>().offsetMin = new Vector2(mascara.gameObject.GetComponent<RectTransform>().offsetMin.x, mascara.gameObject.GetComponent<RectTransform>().offsetMin.y + controlaRolagem);
        controlaRolagem = 0f;
    }

    private void PegaDiferencaMouse()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 posicaoMundo = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            posMouse = new Vector2(posicaoMundo.x, posicaoMundo.y);
        }
        if (Input.GetMouseButton(0))
        {
            Vector3 posicaoMundo = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector2 NposMouse = new Vector2(posicaoMundo.x, posicaoMundo.y);
            if (NposMouse.y != posMouse.y)
            {
                diferenca = NposMouse.y - posMouse.y;
            }
            else
            {
                diferenca = 0f;
            }
            posMouse = NposMouse;
        }
    }

    public void VaiMagia()
    {
        EscondeTudo();
        ResetaRolagem();
        DeletaObjAparecendo();
        CriaObjMagias();
        ondeEsta = 1;

        textos[0].color = new Color(0, 0, 0);
        textos[1].color = new Color(0.3283019f, 0, 0.04686237f, 255);
        textos[2].color = new Color(0, 0, 0);
    }

    public void VaiAtivas()
    {
        EscondeTudo();
        ResetaRolagem();
        DeletaObjAparecendo();
        CriaObjAtivas();
        ondeEsta = 0;

        textos[1].color = new Color(0, 0, 0, 255);
        textos[0].color = new Color(0.3283019f, 0, 0.04686237f, 255);
        textos[2].color = new Color(0, 0, 0, 255);
    }

    public void VaiPassivas()
    {
        EscondeTudo();
        ResetaRolagem();
        DeletaObjAparecendo();
        CriaObjPassivas();
        ondeEsta = 2;

        textos[0].color = new Color(0, 0, 0);
        textos[2].color = new Color(0.3283019f, 0, 0.04686237f, 255);
        textos[1].color = new Color(0, 0, 0);
    }

    private void DeletaObjAparecendo()
    {
        foreach (GameObject obj in objAparecendo)
        {
            Destroy(obj);
        }
        objAparecendo = new List<GameObject>();
    }


    private void CriaObjAtivas()
    {
        DeletaObjAparecendo();

        int quantas;
        int.TryParse(linhasAtivas[0], out quantas);
        int deslocamento = 0;
        if (Screen.width == 1080 && Screen.height == 1920)
        {
            deslocamento = 0;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            deslocamento = -70;
        }
        else if (Screen.width == 720 && Screen.height == 1600)
        {
            deslocamento = 30;
        }
        for (int i = 0; i < quantas; i++)
        {
            int qual = i * 2;
            objAparecendo.Add(Instantiate(layoutHabilidade, mascara));
            Transform nome = objAparecendo[i].transform.Find("NomeHabilidade").gameObject.transform.Find("Text");
            nome.gameObject.GetComponent<Text>().text = linhasAtivas[qual + 1];
            objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
            objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
            if (Screen.width == 1080 && Screen.height == 1920)
            {
                deslocamento += 150;
            }
            else if (Screen.width == 1080 && Screen.height == 2400)
            {
                deslocamento += 150;
            }
            else if (Screen.width == 720 && Screen.height == 1600)
            {
                deslocamento += 115;
            }

            objAparecendo[i].transform.Find("Controller").gameObject.GetComponent<objHabilidadesController>().posHabilidades = i + 1;
        }
    }

    private void CriaObjPassivas()
    {
        DeletaObjAparecendo();

        int quantas;
        int.TryParse(linhasPassivas[0], out quantas);
        int deslocamento = 0;
        if (Screen.width == 1080 && Screen.height == 1920)
        {
            deslocamento = 0;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            deslocamento = -70;
        }
        else if (Screen.width == 720 && Screen.height == 1600)
        {
            deslocamento = 30;
        }
        for (int i = 0; i < quantas; i++)
        {
            int qual = i * 2;
            objAparecendo.Add(Instantiate(layoutHabilidade, mascara));
            Transform nome = objAparecendo[i].transform.Find("NomeHabilidade").gameObject.transform.Find("Text");
            nome.gameObject.GetComponent<Text>().text = linhasPassivas[qual + 1];
            objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
            objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
            if (Screen.width == 1080 && Screen.height == 1920)
            {
                deslocamento += 150;
            }
            else if (Screen.width == 1080 && Screen.height == 2400)
            {
                deslocamento += 150;
            }
            else if (Screen.width == 720 && Screen.height == 1600)
            {
                deslocamento += 115;
            }

            objAparecendo[i].transform.Find("Controller").gameObject.GetComponent<objHabilidadesController>().posHabilidades = i + 1;
        }
    }

    private void CriaObjMagias()
    {
        DeletaObjAparecendo();
        int quantas;
        int.TryParse(linhasMag[0], out quantas);
        int deslocamento = 0;
        if (Screen.width == 1080 && Screen.height == 1920)
        {
            deslocamento = 0;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            deslocamento = -70;
        }
        else if (Screen.width == 720 && Screen.height == 1600)
        {
            deslocamento = 30;
        }
        for (int i = 0; i < quantas; i++)
        {
            int qual = i * 6;
            objAparecendo.Add(Instantiate(layoutMagia, mascara));
            Transform nome = objAparecendo[i].transform.Find("NomeMagia").gameObject.transform.Find("Text");
            nome.gameObject.GetComponent<Text>().text = linhasMag[qual + 1];
            Transform nivel = objAparecendo[i].transform.Find("NívelMagia").gameObject.transform.Find("Nível");
            nivel.gameObject.GetComponent<Text>().text = "Nível: " + linhasMag[qual + 2];
            objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
            objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
            if (Screen.width == 1080 && Screen.height == 1920)
            {
                deslocamento += 150;
            }
            else if (Screen.width == 1080 && Screen.height == 2400)
            {
                deslocamento += 150;
            }
            else if (Screen.width == 720 && Screen.height == 1600)
            {
                deslocamento += 115;
            }

            objAparecendo[i].transform.Find("Controller").gameObject.GetComponent<objHabilidadesController>().posHabilidades = i + 1;
        }
    }


    public void CriaMagia()
    {
        if (ondeEsta == 1)
        {
            padrao.SetActive(false);
            DeletaObjAparecendo();
            criaMagia = Instantiate(criandoMagia, canva);
        }
        if (ondeEsta == 0)
        {
            padrao.SetActive(false);
            DeletaObjAparecendo();
            criaHabilidade = Instantiate(CriandoHabilidade, canva);

        }
        if (ondeEsta == 2)
        {
            padrao.SetActive(false);
            DeletaObjAparecendo();
            criaHabilidade = Instantiate(CriandoHabilidade, canva);
        }
        MudaMadeira(false);
    }

    public void SaiCriaMagia()
    {
        padrao.SetActive(true);
        Destroy(criaMagia);
        linhasMag = File.ReadAllLines(caminhoArquivoMagias);
        if (ondeEsta == 1)
        {
            CriaObjMagias();
        }
        MudaMadeira(true);
    }

    public void SaiCriaHabilidade()
    {
        padrao.SetActive(true);
        Destroy(criaHabilidade);
        linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);
        linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
        if (ondeEsta == 0)
        {
            CriaObjAtivas();
        }
        else if (ondeEsta == 2)
        {
            CriaObjPassivas();
        }
        MudaMadeira(true);
    }

    public void SalvaMagia(string[] salvar)
    {
        string[] novo = salvar;
        List<string> colocar = new List<string>();
        quantasMagias++;
        colocar.Add(quantasMagias.ToString());
        linhasMag = File.ReadAllLines(caminhoArquivoMagias);
        for (int i = 0; i < quantasMagias - 1; i++)
        {
            int qual = 6 * i;
            colocar.Add(linhasMag[qual + 1]);
            colocar.Add(linhasMag[qual + 2]);
            colocar.Add(linhasMag[qual + 3]);
            colocar.Add(linhasMag[qual + 4]);
            colocar.Add(linhasMag[qual + 5]);
            colocar.Add(linhasMag[qual + 6]);
        }
        colocar.Add(novo[0]);
        colocar.Add(novo[1]);
        colocar.Add(novo[2]);
        colocar.Add(novo[3]);
        colocar.Add(novo[4]);
        colocar.Add(novo[5]);

        File.WriteAllLines(caminhoArquivoMagias, colocar);
        linhasMag = File.ReadAllLines(caminhoArquivoMagias);
        MudaMadeira(true);
    }

    public void SalvaHabilidade(string[] salvar)
    {
        string[] novo = salvar;
        List<string> colocar = new List<string>();
        int qualusar1 = 0;
        string[] qualusar2 = { };
        if (ondeEsta == 0)
        {
            quantasAtivas++;
            colocar.Add(quantasAtivas.ToString());
            linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);
            qualusar1 = quantasAtivas;
            qualusar2 = linhasAtivas;
        }
        else if (ondeEsta == 2)
        {
            quantasPassivas++;
            colocar.Add(quantasPassivas.ToString());
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
            qualusar1 = quantasPassivas;
            qualusar2 = linhasPassivas;
        }

        for (int i = 0; i < qualusar1 - 1; i++)
        {
            int qual = 2 * i;
            colocar.Add(qualusar2[qual + 1]);
            colocar.Add(qualusar2[qual + 2]);
        }
        colocar.Add(novo[0]);
        colocar.Add(novo[1]);

        if (ondeEsta == 0)
        {
            File.WriteAllLines(caminhoArquivoAtivas, colocar);
            linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);
        }
        else if (ondeEsta == 2)
        {
            File.WriteAllLines(caminhoArquivoPassivas, colocar);
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
        }
        MudaMadeira(true);
    }

    public void DeletaHabilidade()
    {
        List<string> colocar = new List<string>();
        int qualusar1 = 0;
        string[] qualusar2 = { };
        if (ondeEsta == 0)
        {
            quantasAtivas--;
            colocar.Add(quantasAtivas.ToString());
            linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);
            qualusar1 = quantasAtivas;
            qualusar2 = linhasAtivas;

        }
        else if (ondeEsta == 2)
        {
            quantasPassivas--;
            colocar.Add(quantasPassivas.ToString());
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
            qualusar1 = quantasPassivas;
            qualusar2 = linhasPassivas;
        }
        for (int i = 0; i < qualusar1 + 1; i++)
        {
            int qual = 2 * i;
            if (i + 1 != qualExcluir)
            {
                colocar.Add(qualusar2[qual + 1]);
                colocar.Add(qualusar2[qual + 2]);
            }
        }

        if (ondeEsta == 0)
        {
            File.WriteAllLines(caminhoArquivoAtivas, colocar);
            linhasAtivas = File.ReadAllLines(caminhoArquivoAtivas);
        }
        else if (ondeEsta == 1)
        {
            File.WriteAllLines(caminhoArquivoPassivas, colocar);
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
        }
        else if (ondeEsta == 2)
        {
            File.WriteAllLines(caminhoArquivoPassivas, colocar);
            linhasPassivas = File.ReadAllLines(caminhoArquivoPassivas);
        }
        DeletaObjAparecendo();
        if (ondeEsta == 0)
        {
            CriaObjAtivas();
        }
        if (ondeEsta == 1)
        {
            CriaObjMagias();
        }
        if (ondeEsta == 2)
        {
            CriaObjPassivas();
        }
        CancelaDeletar();
    }

    public void CancelaDeletar()
    {
        Destroy(garantia);
        garantia = null;
    }

    public void DeletaMagia()
    {
        List<string> colocar = new List<string>();
        quantasMagias--;
        colocar.Add(quantasMagias.ToString());
        linhasMag = File.ReadAllLines(caminhoArquivoMagias);
        for (int i = 0; i < quantasMagias + 1; i++)
        {
            int qual = 6 * i;
            if (i + 1 != qualExcluir)
            {
                colocar.Add(linhasMag[qual + 1]);
                colocar.Add(linhasMag[qual + 2]);
                colocar.Add(linhasMag[qual + 3]);
                colocar.Add(linhasMag[qual + 4]);
                colocar.Add(linhasMag[qual + 5]);
                colocar.Add(linhasMag[qual + 6]);
            }
        }
        File.WriteAllLines(caminhoArquivoMagias, colocar);
        linhasMag = File.ReadAllLines(caminhoArquivoMagias);
        DeletaObjAparecendo();
        CriaObjMagias();
        CancelaDeletar();
    }

    public void RevelaHabilidade(int qualHab)
    {
        string[] usando = new string[0];
        if (ondeEsta == 0)
        {
            usando = linhasAtivas;
        }
        if (ondeEsta == 2)
        {
            usando = linhasPassivas;
        }
        DeletaObjAparecendo();
        int quantas;
        int.TryParse(usando[0], out quantas);
        int deslocamento = 0;
        if (Screen.width == 1080 && Screen.height == 1920)
        {
            deslocamento = 0;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            deslocamento = -70;
        }
        else if (Screen.width == 720 && Screen.height == 1600)
        {
            deslocamento = 30;
        }
        for (int i = 0; i < quantas; i++)
        {
            int qual = i * 2;
            if (i + 1 == qualHab)
            {
                objAparecendo.Add(Instantiate(habilidadeAberta, mascara));
                Transform nome = objAparecendo[i].transform.Find("HabilidadeAberta").gameObject.transform.Find("Titulo");
                nome.gameObject.GetComponent<Text>().text = usando[qual + 1];
                Transform nome1 = objAparecendo[i].transform.Find("HabilidadeAberta").gameObject.transform.Find("Descrição");
                nome1.gameObject.GetComponent<Text>().text = usando[qual + 2];
                objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
                objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
                if(Screen.width == 1080 && Screen.height == 1920)
                {
                    deslocamento += 520;
                }
                else if(Screen.width == 1080 && Screen.height == 2400)
                {
                    deslocamento += 600;
                }
                else if (Screen.width == 720 && Screen.height == 1600)
                {
                    deslocamento += 450;
                }


            }
            else
            {
                objAparecendo.Add(Instantiate(layoutHabilidade, mascara));
                Transform nome = objAparecendo[i].transform.Find("NomeHabilidade").gameObject.transform.Find("Text");
                nome.gameObject.GetComponent<Text>().text = usando[qual + 1];
                objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
                objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
                if (Screen.width == 1080 && Screen.height == 1920)
                {
                    deslocamento += 150;
                }
                else if (Screen.width == 1080 && Screen.height == 2400)
                {
                    deslocamento += 150;
                }
                else if (Screen.width == 720 && Screen.height == 1600)
                {
                    deslocamento += 115;
                }
            }

            objAparecendo[i].transform.Find("Controller").gameObject.GetComponent<objHabilidadesController>().posHabilidades = i + 1;
        }
        seHabilidadeAberta = true;
    }

    public void RevelaMagia(int qualMag)
    {
        DeletaObjAparecendo();
        int quantas;
        int.TryParse(linhasMag[0], out quantas);
        int deslocamento = 0;
        if (Screen.width == 1080 && Screen.height == 1920)
        {
            deslocamento = 0;
        }
        else if (Screen.width == 1080 && Screen.height == 2400)
        {
            deslocamento = -70;
        }
        else if (Screen.width == 720 && Screen.height == 1600)
        {
            deslocamento = 30;
        }
        for (int i = 0; i < quantas; i++)
        {
            int qual = i * 6;
            if (i + 1 == qualMag)
            {
                objAparecendo.Add(Instantiate(magiaAberta, mascara));
                Transform nome = objAparecendo[i].transform.Find("HabilidadeAberta").gameObject.transform.Find("Titulo");
                nome.gameObject.GetComponent<Text>().text = linhasMag[qual + 1];
                Transform nome1 = objAparecendo[i].transform.Find("HabilidadeAberta").gameObject.transform.Find("Descrição");
                nome1.gameObject.GetComponent<Text>().text = linhasMag[qual + 6];
                Transform nivel = objAparecendo[i].transform.Find("Nível").gameObject.transform.Find("Text");
                nivel.gameObject.GetComponent<Text>().text = linhasMag[qual + 2];
                Transform conjuração = objAparecendo[i].transform.Find("TempoConjuração").gameObject.transform.Find("Text");
                conjuração.gameObject.GetComponent<Text>().text = linhasMag[qual + 3];
                Transform duracao = objAparecendo[i].transform.Find("Duração").gameObject.transform.Find("Text");
                duracao.gameObject.GetComponent<Text>().text = "Duração: " + linhasMag[qual + 5];
                Transform alcance = objAparecendo[i].transform.Find("Alcance").gameObject.transform.Find("Text");
                alcance.gameObject.GetComponent<Text>().text = linhasMag[qual + 4];
                objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
                objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
                if (Screen.width == 1080 && Screen.height == 1920)
                {
                    deslocamento += 510;
                }
                else if (Screen.width == 1080 && Screen.height == 2400)
                {
                    deslocamento += 590;
                }
                else if (Screen.width == 720 && Screen.height == 1600)
                {
                    deslocamento += 440;
                }
            }
            else
            {
                objAparecendo.Add(Instantiate(layoutMagia, mascara));
                Transform nome = objAparecendo[i].transform.Find("NomeMagia").gameObject.transform.Find("Text");
                nome.gameObject.GetComponent<Text>().text = linhasMag[qual + 1];
                Transform nivel = objAparecendo[i].transform.Find("NívelMagia").gameObject.transform.Find("Nível");
                nivel.gameObject.GetComponent<Text>().text = "Nível: " + linhasMag[qual + 2];
                objAparecendo[i].GetComponent<RectTransform>().offsetMax = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMax.x, objAparecendo[i].GetComponent<RectTransform>().offsetMax.y - deslocamento);
                objAparecendo[i].GetComponent<RectTransform>().offsetMin = new Vector2(objAparecendo[i].GetComponent<RectTransform>().offsetMin.x, objAparecendo[i].GetComponent<RectTransform>().offsetMin.y - deslocamento);
                if (Screen.width == 1080 && Screen.height == 1920)
                {
                    deslocamento += 150;
                }
                else if (Screen.width == 1080 && Screen.height == 2400)
                {
                    deslocamento += 150;
                }
                else if (Screen.width == 720 && Screen.height == 1600)
                {
                    deslocamento += 115;
                }
            }

            objAparecendo[i].transform.Find("Controller").gameObject.GetComponent<objHabilidadesController>().posHabilidades = i + 1;
        }
        seMagiaAberta = true;
    }

    public void CriaTelaDeleta(int qual)
    {
        garantia = Instantiate(objGarantia, canva);
        Text mudar = garantia.transform.Find("NomeHabilidade").gameObject.GetComponent<Text>();
        if (ondeEsta == 1)
        {
            mudar.text = linhasMag[((qual - 1) * 6) + 1] + "?";
        }
        else if (ondeEsta == 0)
        {
            mudar.text = linhasAtivas[((qual - 1) * 2) + 1] + "?";
        }
        else if (ondeEsta == 2)
        {
            mudar.text = linhasPassivas[((qual - 1) * 2) + 1] + "?";
        }
        qualExcluir = qual;
    }

    public void EscondeTudo()
    {
        DeletaObjAparecendo();
        if (ondeEsta == 0)
        {
            CriaObjAtivas();
        }
        if (ondeEsta == 1)
        {
            CriaObjMagias();
        }
        if (ondeEsta == 2) 
        {
            CriaObjPassivas();
        }
        seHabilidadeAberta = false;
        seMagiaAberta = false;
    }

    public int PassaOndeEsta()
    {
        return ondeEsta;
    }

    public void Fechar()
    {
        Application.Quit();
    }
}