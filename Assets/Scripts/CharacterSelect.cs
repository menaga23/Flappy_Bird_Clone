using UnityEngine;

public class CharacterSelect : MonoBehaviour
{
    public GameObject birdRedButton;
    public GameObject birdBlueButton;
    public GameObject birdGreenButton;
    public SpriteRenderer playingBirdSprite;

    public void SelectRed()
    {
        PlayerPrefs.SetFloat("BirdColorR", 1f);
        PlayerPrefs.SetFloat("BirdColorG", 0.6f);
        PlayerPrefs.SetFloat("BirdColorB", 0.6f);
        ApplyColorNow(1f, 0.6f, 0.6f);
        HighlightSelected(birdRedButton);
    }

    public void SelectBlue()
    {
        PlayerPrefs.SetFloat("BirdColorR", 0.6f);
        PlayerPrefs.SetFloat("BirdColorG", 0.6f);
        PlayerPrefs.SetFloat("BirdColorB", 1f);
        ApplyColorNow(0.6f, 0.6f, 1f);
        HighlightSelected(birdBlueButton);
    }

    public void SelectGreen()
    {
        PlayerPrefs.SetFloat("BirdColorR", 0.6f);
        PlayerPrefs.SetFloat("BirdColorG", 1f);
        PlayerPrefs.SetFloat("BirdColorB", 0.6f);
        ApplyColorNow(0.6f, 1f, 0.6f);
        HighlightSelected(birdGreenButton);
    }

    void ApplyColorNow(float r, float g, float b)
    {
        if (playingBirdSprite != null)
        {
            playingBirdSprite.color = new Color(r, g, b);
        }
    }

    void HighlightSelected(GameObject selected)
    {
        birdRedButton.transform.localScale = Vector3.one;
        birdBlueButton.transform.localScale = Vector3.one;
        birdGreenButton.transform.localScale = Vector3.one;

        selected.transform.localScale = Vector3.one * 1.3f;
    }
}