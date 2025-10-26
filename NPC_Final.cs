using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.UI;

public class NPC_Final : MonoBehaviour 
{
    public List<Transform> positionsNAV = new List<Transform>();
    NavMeshAgent NPC_NAV;
    int i = 0;
    public bool dialogueController = false;
   public static bool skipd;
    Animator anim;

    public Canvas CanvasBox;
    public Text Dialogue_Text;
public bool enemy= false;
    int npcText = 0;
    int npccheck=0;
    public string[] dialogue_text_NPC1 = {
        "NPC1 res1",
        "Player res1",
        "NPC1 res2",
        "Player res2"
    };


    void Start()
    {
        NPC_NAV = GetComponent<NavMeshAgent>();
        anim = GetComponent<Animator>();
        Dialogue_Text.text = null;
        CanvasBox.enabled = false;
        skipd = false;
    }

    void OnTriggerEnter(Collider other){

        if(other.tag == "PlayerArmature"){
            CanvasBox.enabled = true;
            Dialogue_Text.text = dialogue_text_NPC1[0];
           
        }

    }

    void OnTriggerStay(Collider other){
        if(other.tag == "PlayerArmature" && enemy==false){
            dialogueController = true;
            anim.SetBool("walk",false);
            NPC_NAV.destination = gameObject.transform.position;
            npccheck = dialogue_text_NPC1.Length;
            npccheck=npccheck-1;
            if (Input.GetKeyDown(KeyCode.E) && npccheck!=npcText )
            {
                npcText++;
                Dialogue_Text.text = dialogue_text_NPC1[npcText];
                Debug.Log(npcText);
                print(npcText);
                }
            else if (skipd == true && npccheck != npcText)
            {
                npcText++;
                Dialogue_Text.text = dialogue_text_NPC1[npcText];
                Debug.Log(npcText);
                skipd = false;
            }
          
        }
        else 
        {
            dialogueController = false;
            CanvasBox.enabled = false;
            Dialogue_Text.text = null;
            npcText = 0;
            enemy =true;    
        }
        
    }

    void OnTriggerExit(Collider other){
        if(other.tag == "PlayerArmature"){
            dialogueController = false;
            CanvasBox.enabled = false;
            Dialogue_Text.text = null;
            npcText = 0;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(dialogueController == false && positionsNAV.Count != 0 ){

            if (Vector3.Distance(transform.position, positionsNAV[i].position) < 2f)
            {
            i++;
            anim.SetBool("walk",false);
            if (i >= positionsNAV.Count)
            {
                i = 0;
            }
            }
            else
            {
            anim.SetBool("walk",true);
            NPC_NAV.destination = positionsNAV[i].position;
            }

            int layerMask = 1 << 8;
            RaycastHit hit;

            if(Physics.Raycast(transform.position, transform.TransformDirection(Vector3.forward), out hit, Mathf.Infinity, layerMask))
            {
                // Debug.DrawRay(transform.position, transform.TransformDirection(Vector3.forward)*hit.distance, Color.yellow);

            }
        }

    }
   
    public static void Skipi()
    {
       
       skipd = true;

       
    }
}
