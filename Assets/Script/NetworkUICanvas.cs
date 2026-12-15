using Unity.Netcode;
using Unity.Netcode.Transports.UTP;
using UnityEngine;
using UnityEngine.UI;
using System.Net;
using System.Net.Sockets;
using TMPro;
using System;

public class NetworkUICanvas : MonoBehaviour
{
    
    [SerializeField] private Button ButtonCreateServer;
    [SerializeField] private Button ButtonJoinServer;
    [SerializeField] private Button ButtonDisconnectServer;

    [SerializeField] private TextMeshProUGUI ServerIPText;
    [SerializeField] private TextMeshProUGUI ServerIPTextPublic;
    [SerializeField] private TMP_InputField InputServerIP;

    [SerializeField] private ushort port = 7777; //Puerto de conexion

    [SerializeField] private TMP_InputField InputPlayerName;

    [SerializeField] private GameObject panelMainMenu;
    [SerializeField] private GameObject panelRegisterClient;
    [SerializeField] private GameObject panelLobbyClient;

    [SerializeField] private TextMeshProUGUI NamePlaceHolderClient;
    [SerializeField] private TextMeshProUGUI IpPlaceHolderClient;

    private NetworkManager manager;
    private UnityTransport transport; //transporte de datos entre dispositivos

    [SerializeField] public GameObject panelClientDisconnected;

    private bool failed = false;
    private void Start()
    {
        // Obtenemos el NetworkManager
        manager = NetworkManager.Singleton;

        if (manager == null)
        {
            Debug.LogError("No se ha encontrado el NetworkManager.");
            return;
        }

        manager.OnClientDisconnectCallback += OnClientDisconnected;

        transport = manager.GetComponent<UnityTransport>();

        if (transport == null)
        {
            Debug.LogError("No se ha encontrado UnityTransport.");
            return;
        }

        // Conectamos cada botón con su método
        ButtonCreateServer.onClick.AddListener(CreateServer);
        ButtonJoinServer.onClick.AddListener(JoinServer);
        ButtonDisconnectServer.onClick.AddListener(DisconnectServer); 
    }

    /// <summary>
    /// METODOS QUE CONTROLAN EL TEMA DE DESCONEXION DEL SERVIDOR
    /// </summary>

    //Metodo que se ejecuta cuando un cliente es desconectado
    private void OnClientDisconnected(ulong clientId)
    {
        // Miramos que sea cliente no Host
        if (!manager.IsHost && clientId == manager.LocalClientId)
        {
            Debug.Log("El cliente se ha desconectado del servidor.");

            // Mostramos el panel de que se ha sido desconectado
            panelClientDisconnected.SetActive(true);

            // No mostramos el menu principal
            panelMainMenu.SetActive(false);
        }
    }

    //Metodo para desconectar el servidor
    public void DisconnectServer()
    {
        NetworkManager.Singleton.Shutdown(); //Desconectamos el servidor
        Debug.Log("Estado del servidor desconectado");
        
    }

    /// <summary>
    /// METODOS QUE SE EJECUTAN UNA VEZ POR HOST O CLIENTE (UNIRSE O CREAR SERVIDOR)
    /// </summary>

    //Metodo que crea el servidor
    private void CreateServer()
    {
        PlayerPrefs.SetString("PlayerName", InputPlayerName.text.Trim()); //Guardamos en playerprefs el nombre del jugador (host)

        transport.SetConnectionData("127.0.0.1", port, "0.0.0.0");

        bool started = manager.StartHost(); //Se inicia el modo HOST

        if (started) //si se ha iniciado
        {
            string ip = GetLocalIP(); //gaurda la ip en un string

            string publicIP = GetPublicIP();

            ServerIPText.text = "Ip: " + ip + ":" + port; //se imprime por pantalla la ip privada

            ServerIPTextPublic.text = "Ip publica: " + publicIP + ":" + port; //se imprime por pantalla la ip publica

            Debug.Log("Servidor local creado" + ip);
            Debug.Log("Servidor public creado" + publicIP);

        }
        else
        {
            Debug.LogError("No se ha podido crear el servidor.");
        }
    }

    private void JoinServer() //metodo para unirte al servidor
    {
        PlayerPrefs.SetString("PlayerName", InputPlayerName.text.Trim()); //guardamos el nombre del jugador (clientes)
        PlayerPrefs.Save();

        string ip = InputServerIP.text.Trim(); //se obtiene la ip que ha introducido el cliente eliminando espacios

        string playerName = InputPlayerName.text.Trim();

        if (string.IsNullOrEmpty(ip) || string.IsNullOrEmpty(playerName))
        {
            Debug.LogWarning("No se ha introducido nada");

            NamePlaceHolderClient.text = ("No has introducido el nombre");
            IpPlaceHolderClient.text = ("No has introducido ninguna ip");

            if (string.IsNullOrEmpty(playerName))
            {
                NamePlaceHolderClient.text = ("No has introducido el nombre");

            }
            else if (string.IsNullOrEmpty(ip))
            {
                IpPlaceHolderClient.text = ("No has introducido el ip");
            }

            failed = true;
        }

        if (!IPAddress.TryParse(ip, out IPAddress address) || address.AddressFamily != AddressFamily.InterNetwork)
        {
            IpPlaceHolderClient.text = "La IP introducida no es válida";
            InputServerIP.text = "";

            failed = true;
        }

        if (failed)
        {
            failed = false;
            return;
        }

        panelRegisterClient.SetActive(false);
        panelLobbyClient.SetActive(true);
        panelMainMenu.SetActive(false);

        transport.SetConnectionData(ip, port); //configuramos el transport para que se conecte a la ip que ha puesto el jugador

        bool connected = manager.StartClient(); //se inicia el cliente

        if (!connected)
        {
            Debug.LogError("No se ha podido iniciar el cliente.");
        }
    }


    /// <summary>
    /// METODOS PARA SACAR LAS IP
    /// </summary>

    //Metodo para sacar la IP publica
    private string GetPublicIP()
    {
        try
        {
            using (WebClient client = new WebClient())
            {
                return client.DownloadString("https://api.ipify.org").Trim();
            }
        }
        catch (Exception e)
        {
            Debug.LogError("Error obteniendo la IP pública: " + e.Message);
            return "No disponible";
        }
    }

    //Metodo para sacar la ip local del pc
    private string GetLocalIP() //metodo para sacar la IP local
    {
        foreach (IPAddress ip in Dns.GetHostEntry(Dns.GetHostName()).AddressList) //recorremos todas las direcciones IP de nuestro PC
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork && !IPAddress.IsLoopback(ip)) //buscamos una dirección IPv4 que no sea de loopback
            {
                return ip.ToString();
            }
        }

        return "127.0.0.1";
    }







}