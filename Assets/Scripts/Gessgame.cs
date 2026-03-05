using TMPro;
using Unity.Mathematics;
using UnityEngine;


public class Gessgame : MonoBehaviour
{

    public TMP_InputField userInput;
    public TMP_Text gessRound;
    public TMP_Text hint;
    public GameObject alertTab;
    public GameObject wonTab;
    public GameObject loseTab;

    public int randomNumber;
    public int roundCount = 1;

    void Start()
    {
        gessRound.SetText("01");
        roundCount = 0;
        randomNumber = UnityEngine.Random.Range(1, 11);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void GessButtonClick() 
    {
        if (randomNumber == int.Parse(userInput.text))
        {
            //Debug.Log("Equal");
            //YOU WON
            wonTab.SetActive(true);
        }
        else
        {
            alertTab.SetActive(true);
            if (randomNumber < int.Parse(userInput.text))
            {
                Debug.Log("Try Less");
                hint.SetText("Hint : Too Low!");
            }
            else
            {
                Debug.Log("Try High");
                hint.SetText("Hint : Too High!");
            }
        }


        if(roundCount >= 2)
        {
            gessRound.SetText("--");
            loseTab.SetActive(true);
        }
        roundCount++;
        gessRound.SetText("0"+(roundCount+1));
    }

    public void CancleButtonClicked() 
    {
        userInput.SetTextWithoutNotify("");
    }

    public void ClickOkayButton() {
        userInput.SetTextWithoutNotify("");
        alertTab.SetActive(false);
    }

    public void ResetGame()
    {
        wonTab.SetActive(false);
        loseTab.SetActive(false);
        gessRound.SetText("--");
        userInput.SetTextWithoutNotify("");
        roundCount = 1;
        Start();
    }


}
