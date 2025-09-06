using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;
using Photon.Realtime;
public class ConnectionPhoton : MonoBehaviourPunCallbacks
{
    //carro da corrida
    public GameObject car1;
    public GameObject car2;
    public GameObject car3;
    //painel do jogo
    public GameObject painelLogin;
    //Nome do jogador
    public TextMeshProUGUI playerName;
    // Mensagem de inicio
    public TextMeshProUGUI textHUD;

    void Start()
    {
        textHUD.text = "";
    }
    //start game
    public void Login()
    {
        painelLogin.SetActive(false);
        PhotonNetwork.NickName = playerName.text;
        PhotonNetwork.ConnectUsingSettings();
    }

    public override void OnConnectedToMaster()
    {
        base.OnConnectedToMaster();
        Debug.Log("Conectado!!!!!!");
        Debug.Log("Entrando em uma sala de espera....");
        PhotonNetwork.JoinLobby();
    }

    public override void OnJoinedLobby()
    {
        base.OnJoinedLobby();
        Debug.Log("Entrou em uma sala de espera...");
        Debug.Log("Entrando na sala do jogo ...");
        PhotonNetwork.JoinRandomRoom();
    }

    public override void OnJoinRandomFailed(short returnCode, string message)
    {
        base.OnJoinRandomFailed(returnCode, message);
        Debug.Log("Não foi possível entrar em uma sala.");
        Debug.Log("Criando uma nova sala...");
        PhotonNetwork.CreateRoom(null, new RoomOptions() { MaxPlayers = 3 });
        Debug.Log("Entrando na sala do jogo ...");
    }

    public override void OnJoinedRoom()
    {
        base.OnJoinedRoom();
        Debug.Log("Jogador já esta na sala do jogo...");
        textHUD.text = "WAIT";
        //criar o player
        Vector3 pos = transform.position;
        if (PhotonNetwork.CurrentRoom.PlayerCount == 1)
        {
            pos.x = -6f;
            //Cria op objeto para todos os players
            PhotonNetwork.Instantiate(car1.name, pos, Quaternion.identity, 0);
        }
        if (PhotonNetwork.CurrentRoom.PlayerCount == 2)
        {
            pos.x = 0f;
            //Cria op objeto para todos os players
            PhotonNetwork.Instantiate(car2.name, pos, Quaternion.identity, 0);
        }
        if (PhotonNetwork.CurrentRoom.PlayerCount == 3)
        {
            pos.x = 6f;
            //Cria op objeto para todos os players
            PhotonNetwork.Instantiate(car3.name, pos, Quaternion.identity, 0);
        }

    }

    public override void OnDisconnected(DisconnectCause cause)
    {
        base.OnDisconnected(cause);
        Debug.Log("Desconectado do jogo...");
    }

    void Update()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            PhotonNetwork.Disconnect();
        }

        if (PhotonNetwork.InRoom && PhotonNetwork.CurrentRoom.PlayerCount == 3)
        {
            textHUD.text = "GO";
        }

        if (Finish.finish)
        {
            textHUD.text = "";
        }
    }
}
