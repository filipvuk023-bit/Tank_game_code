using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Video;

public class HoverVideoSwap : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public VideoPlayer videoPlayer;
    public VideoClip defaultClip;
    public VideoClip hoverClip;

    public void OnPointerEnter(PointerEventData eventData)
    {
        videoPlayer.clip = hoverClip;
        videoPlayer.Play();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        videoPlayer.clip = defaultClip;
        videoPlayer.Play();
    }
}
