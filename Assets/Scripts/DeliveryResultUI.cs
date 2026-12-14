using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class DeliveryResultUI : MonoBehaviour
{
    private const string POPUP = "Popup";

    [SerializeField] private Image backgroundImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI messageText;
    [SerializeField] private Color successColor;
    [SerializeField] private Color failedColor;
    [SerializeField] private Sprite successSprite;
    [SerializeField] private Sprite failedSprite;

    private Animator animator;

    private void Awake()
    {
        animator = GetComponent<Animator>();
    }

    private void Start()
    {
        DeliveryManager.Instance.OnRecipeSuccess += DeliveryManager_OnRecipeSuccess;
        DeliveryManager.Instance.OnRecipeFailed += DeliveryManager_OnRecipeFailed;

        gameObject.SetActive(false);
    }

    private void DeliveryManager_OnRecipeFailed(object sender, System.EventArgs e)
    {
        animator.SetTrigger(POPUP);
        ShowResult(failedColor, failedSprite, "DELIVERY\nFAILED");
    }

    private void DeliveryManager_OnRecipeSuccess(object sender, System.EventArgs e)
    {
        animator.SetTrigger(POPUP);
        ShowResult(successColor, successSprite, "DELIVERY\nSUCCESS");
    }

    private void ShowResult(Color color, Sprite sprite, string message)
    {
        gameObject.SetActive(true);
        backgroundImage.color = color;
        iconImage.sprite = sprite;
        messageText.text = message;

        CancelInvoke(nameof(Hide));
        Invoke(nameof(Hide), 1.5f);
    }

    private void Hide()
    {
        gameObject.SetActive(false);
    }
}