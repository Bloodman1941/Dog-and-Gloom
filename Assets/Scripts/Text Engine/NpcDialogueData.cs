using UnityEngine;
using static UnityEditor.ShaderData;
using static UnityEngine.Rendering.DebugUI.Table;

public class Dialogue
{
    public string npcName;
    [TextArea(2, 5)]
    public string[] lines;
}

public class NpcDialogueData : MonoBehaviour

{

    public string[] GetLinesBySpriteName(string spriteName)
    {
        foreach (Dialogue line in Dialoguelines)
        {
            if (line.npcName == spriteName)
            {
                return line.lines;
            }
        }

        Debug.LogWarning("No dialogue chunk found for sprite: " + spriteName);
        return null;
    }


    //[TextArea(2, 5)]
    public Dialogue[] Dialoguelines = new Dialogue[]
     {
        new Dialogue
        {
            npcName = "Merchant",
            lines = new string[]
            {
                "Heading into the dungeon? Take a look. Everything on this counter is for sale.",
                "#How do you count coins with paws?",
                "Slowly. Exact change, please.",
                "@Dog, hurry up and pick something!"
            }
        },
        new Dialogue
        {
            npcName = "Guard",
            lines = new string[]
            {
                "Halt. State your business! ",
                "#We’re here to see the princess.",
                "Very well. You, keep your hands where I can see them.",
                "@My hands are already up! Can you just move?",
            }
        },

        new Dialogue
        {
            npcName = "King",
            lines = new string[]
            {
                "My people need someone brave enough to face the witch.",
                "#We’ll do everything we can.",
                "@We? You answered suspiciously fast.",
                "Bring peace back to this kingdom, and you shall be rewarded.",
                "@There it is. You should have opened with that."
            }
        },

        new Dialogue
        {
            npcName = "Princess",
            lines = new string[]
            {
                "The guard still announces me every morning. Yesterday he barked halfway through my name.",
                "@He made me stand outside with my hands up. I’d call the barking an improvement.",
                "#We’re going after the witch.",
                "Good. Next time you visit, I’d like to shake your hand myself.",
                "@I can shake it now. Just don’t ask me to open a jar afterward.",
                "I- wasn’t going to.",
                "@Thank you. You’re my favorite person in this castle."
            }
        },

        new Dialogue
        {
            npcName = "OldMan",
            lines = new string[]
            {
                "You’re going after the witch? Sit down. I have some advice",
                "#What is it?",
                "Give me a minute. I had it before I sat down.",
                "@Great. You forget everything on your the way to the bench",
                "Oh I remember! Take Gloom with you.",
                "@I’m already here. You could’ve started with that."
                
            }
        },

        new Dialogue
        {
            npcName = "OldMaid",
            lines = new string[]
            {
                "Come closer, dear. Let me have a look at you.",
                "#Is something wrong?",
                "Nothing a meal and a good night’s sleep wouldn’t help.",
                "@Thanks for nothing, can you prescribe those to the entire kingdom?",
                "You could use a better attitude, too.",
                "@Unfortunately, my condition is permanent."

            }
        },

        new Dialogue
        {
            npcName = "Woman",
            lines = new string[]
            {
                "You’re the ones going after the witch? I expected someone taller.",
                "#We get that a lot.",
                "@And yet people keep finding new ways to say it.",
                "I meant no offense. I’m glad someone is helping.",
                "@Wonderful. Tell everyone we’re terrifying. Start a rumor."

            }
        },

        new Dialogue
        {
            npcName = "OldWoman",
            lines = new string[]
            {
                "If you call me adorable, I’m sending you away.",
                "#I wasn’t going to.",
                "Good. Gloom, could you move that stool?",
                "@Sure. Does everyone get a turn borrowing my hands today?",
                "Only if you keep standing around looking useful",
                "@…Where do you want the stool?"
            }
        }
    };
}
