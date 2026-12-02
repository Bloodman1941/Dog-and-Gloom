using System;
using System.Collections;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using static UnityEditor.Rendering.MaterialUpgrader;

public class UI_Assistant : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private TextWriter textwriter;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private GameObject textBox;
    [SerializeField] private Image portrait;

    public String[] TextToType = { "Hello World", "Lets get started!" };
    public float TextSpeed = 0.5f;
    int textIndex = 0;
    string globalSpriteName;

    [Header("NPC Portraits")]
    [SerializeField] private Sprite playerPortrait;
    [SerializeField] private Sprite gloomPortrait;
    [SerializeField] private Sprite merchantPortrait, guardPortrait, kingPortrait, princessPortrait, oldManPortrait, womanPortrait, oldMaidPortrait, oldWomanPortrait;


    //private Text messageText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Start()
    {
        //messageText.text = "Hello World";
        //textwriter.AddWriter(messageText, TextToType, TextSpeed);
        //PlayDialogue(TextToType);
        textBox.SetActive(false);

    }

    public void SetDialogue(string[] newText, string currentSpriteName) {
        textIndex = 0;
        TextToType = newText;
        textBox.SetActive(true);
        //GetComponent<SpriteRenderer>().enabled = true;
        globalSpriteName = currentSpriteName;
        PlayDialogue(TextToType, currentSpriteName);
    }

    // Update is called once per frame
    private void Awake()
    {
        //messageText = transform.Find("TextEngineBox/CanvasMessage/Message").GetComponent<Text>();
        
    }

    public void PlayDialogue(string[] showText, string currentSpriteName)//public void PlayDialogue(string[] newText)
    {
        //portrait.sprite = merchantPortrait;
        portrait.sprite = findPortrait(showText[textIndex], currentSpriteName);
        textwriter.AddWriter(messageText, showText[textIndex], TextSpeed);        
   
    }

    private void Update()
    {
        if (Input.GetMouseButtonUp(0))
        {
            UnityEngine.Debug.Log("Index: "+TextToType);
            if (textIndex < TextToType.Length)
            {
                PlayDialogue(TextToType, globalSpriteName);
                textIndex++;
            }
            else
            {
                // All lines finished
                messageText.text = "";
                textBox.SetActive(false);
                //gameObject.SetActive(false);
            }

        }
    }

    private Sprite findPortrait(string line, string spriteName) {
        portrait.fillAmount = 0.726f;
        if (line[0] == '#') {
            portrait.fillAmount = 0.86f;
            return playerPortrait;
        } else if (line[0] == '@') {
            portrait.fillAmount = 1f;
            return gloomPortrait;
        }
        else {
            switch (spriteName)
            {
                case "Guard":
                    return guardPortrait;

                case "King":
                    return kingPortrait;

                case "Princess":
                    return princessPortrait;

                case "Merchant":
                    return merchantPortrait;

                case "OldMan":
                    return oldManPortrait;

                case "OldMaid":
                    return oldMaidPortrait;

                case "Woman":
                    return womanPortrait;

                case "OldWoman":
                    return oldWomanPortrait;
                default:
                    return null;
            }
            
        }
    }
    
}
