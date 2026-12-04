using TMPro; 
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class UpgradeButtonUI : MonoBehaviour
{
    [Header("Системы")]
    [SerializeField] private UpgradeManager upgradeManager;
    [SerializeField] private CurrencyManager _currencyManager;

    [Header("Настройки прокачки")]
    [SerializeField] private StatType statToUpgrade; 
    [SerializeField] private int currentCost = 20;
    public int CurrentCost => currentCost;
    [SerializeField] private float upgradeAmount = 5f;
    [SerializeField] private int costIncreasePerLevel = 15; 

    [Header("UI Элементы")]
    [SerializeField] private TextMeshProUGUI costText;


    private Button upgradeButton;
    private Color _baseButtonColor;
    private Image _buttonImage;

    private void Awake()
    {
        upgradeButton = GetComponent<Button>();
        _buttonImage = upgradeButton.GetComponent<Image>();
        _baseButtonColor = _buttonImage.color;
        UpdateUIText();
    }

    private void OnEnable()
    {
        upgradeButton.onClick.AddListener(OnButtonClicked);
        _currencyManager.OnCoinsChanged += ChangeButtonColor;

        ChangeButtonColor(_currencyManager.Coins);
    }

    private void OnDisable()
    {
        upgradeButton.onClick.RemoveListener(OnButtonClicked);
        _currencyManager.OnCoinsChanged -= ChangeButtonColor;
    }

    private void OnButtonClicked()
    {
        bool success = upgradeManager.ProcessUpgrade(statToUpgrade, currentCost, upgradeAmount);

        if (success)
        {
            currentCost += costIncreasePerLevel;
            UpdateUIText();
            ChangeButtonColor(_currencyManager.Coins);
        }
    }

    private void UpdateUIText()
    {
        if (costText != null)
        {
            costText.text = currentCost.ToString();
        }
    }

    private void ChangeButtonColor(int coins)
    {
        if (coins >= currentCost) _buttonImage.color = Color.green;

        else _buttonImage.color = _baseButtonColor;
    }
}