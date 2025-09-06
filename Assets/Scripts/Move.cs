using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Photon.Pun;

public class Move : MonoBehaviour
{
    private PhotonView pv;
    public TextMeshProUGUI textName;

    void Start()
    {
        pv =  GetComponent<PhotonView>();
        textName.text = pv.Owner.NickName;
    }

    void Update()
    {
        if (pv.IsMine)
        {
            //voltar aqui depois!!!!
            if (Input.GetKeyUp(KeyCode.Space) && PhotonNetwork.CurrentRoom.PlayerCount >=3 && Finish.finish == false)
            {
                transform.Translate(new Vector3(0,0,10*Time.deltaTime));
            }
        }
    }
}
