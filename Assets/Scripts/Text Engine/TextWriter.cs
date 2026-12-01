using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class TextWriter : MonoBehaviour {

    private TextMeshProUGUI uiText;
    private string textToWrite;
    private int characterIndex;
    private int baseIndex;
    private float timePerCharacter;
    private float timer;

    public void AddWriter(TextMeshProUGUI uiText, string textToWrite, float timePerCharacter)
    {
        this.uiText = uiText;
        this.textToWrite = textToWrite;
        this.timePerCharacter = timePerCharacter;
        this.timePerCharacter = timePerCharacter;
        characterIndex = 0;
        baseIndex = 0;
        if (textToWrite[0] == '@' || textToWrite[0] == '#') {
            baseIndex = 1;
        }        
    }


    private void Update()
    {
        if (uiText != null)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
            {
                timer += timePerCharacter;
                characterIndex++;
                uiText.text = textToWrite.Substring(baseIndex, characterIndex-baseIndex);

                if (characterIndex >= textToWrite.Length)
                {
                    // Entire string has been displayed — stop the writer
                    uiText = null;
                    return;
                }

            }


        }
    }
}
