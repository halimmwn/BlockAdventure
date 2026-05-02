using UnityEngine;
using UnityEngine.UI;

public class SoundToggleButton : MonoBehaviour
{
    public Sprite musicOnSprite;
    public Sprite musicOffSprite;
    private Image buttonImage;

    private void Start()
    {
        buttonImage = GetComponent<Image>();
        UpdateButtonIcon();
    }

    public void OnButtonClick()
    {
        SoundManager.Instance.ToggleMusic();
        UpdateButtonIcon();
    }

    private void UpdateButtonIcon()
    {
        if (SoundManager.Instance.IsMusicActive())
        {
            buttonImage.sprite = musicOnSprite;
        }
        else
        {
            buttonImage.sprite = musicOffSprite;
        }
    }
}