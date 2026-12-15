using TMPro;
using UnityEngine;

public class TextUpdate : MonoBehaviour
{
    public TMP_Text hiddenA;
    public TMP_Text scoreDisplay;
    public TMP_Text hiddenB;
    public GameObject SpriteA;
    public GameObject SpriteB;
    public GameObject SpriteC;
    public GameObject SpriteD;
    public GameObject SpriteE;
    public int currentScore;
    public AudioClip foundMe;
    public AudioSource audioSource;
    public GameObject foundThem;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentScore = 0;
       audioSource = GetComponent<AudioSource>();
        foundThem.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {

        if (scoreDisplay != null)
        {
            scoreDisplay.text = $"Score: {currentScore}";
        }
    }

    public void UpdateText(string spriteClicked)
    {
    if (spriteClicked == "A")
        {
            SpriteA.SetActive(false);
            currentScore++;
            audioSource.PlayOneShot(foundMe);
            
        }
    if (spriteClicked == "B")
        {
            SpriteB.SetActive(false);
            currentScore++;
            audioSource.PlayOneShot(foundMe);
        }
        if (spriteClicked == "C")
        {
            SpriteC.SetActive(false);
            currentScore++;
            audioSource.PlayOneShot(foundMe);
        }
        if (spriteClicked == "D")
        {
            SpriteD.SetActive(false);
            currentScore++;
            audioSource.PlayOneShot(foundMe);
        }
        if (spriteClicked == "E")
        { 
            SpriteE.SetActive(false);
            currentScore++;
            audioSource.PlayOneShot(foundMe);
        }
        if (currentScore == 5)
        {
            foundThem.SetActive(true);
        }
    }
}
