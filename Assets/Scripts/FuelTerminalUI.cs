using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FuelTerminalUI : MonoBehaviour
{
    [Header("Елементи форми термінала")]
    public TMP_Dropdown fuelDropdown;
    public Slider volumeSlider;
    public TMP_Text volumeLabel;
    public TMP_Text summaryText;
    public Button confirmButton;
    public Button resetButton;

    private readonly string[] fuelNames = { "А-95 Євро", "ДП Євро", "Газ LPG" };
    private readonly float[] fuelPrices = { 56.50f, 54.00f, 35.00f };

    void Start()
    {
        if (fuelDropdown != null)
        {
            fuelDropdown.ClearOptions();
            fuelDropdown.AddOptions(new List<string>
            {
                "А-95 Євро (56.50 грн/л)",
                "ДП Євро (54.00 грн/л)",
                "Газ LPG (35.00 грн/л)"
            });
            fuelDropdown.onValueChanged.AddListener(_ => UpdateSummary());
        }

        if (volumeSlider != null)
            volumeSlider.onValueChanged.AddListener(_ => UpdateSummary());

        if (confirmButton != null)
            confirmButton.onClick.AddListener(OnConfirmOrder);

        if (resetButton != null)
            resetButton.onClick.AddListener(OnResetForm);

        UpdateSummary();
    }

    public void UpdateSummary()
    {
        int index = fuelDropdown != null ? fuelDropdown.value : 0;
        float liters = volumeSlider != null ? volumeSlider.value : 20f;
        float total = liters * fuelPrices[index];

        if (volumeLabel != null)
            volumeLabel.text = $"Об'єм заправки: {liters:0} л";

        if (summaryText != null)
        {
            summaryText.color = new Color(1f, 0.9f, 0.4f);
            summaryText.text = $"{fuelNames[index]} | {liters:0} л | До сплати: {total:F2} грн";
        }
    }

    public void OnConfirmOrder()
    {
        int index = fuelDropdown != null ? fuelDropdown.value : 0;
        float liters = volumeSlider != null ? volumeSlider.value : 20f;
        float total = liters * fuelPrices[index];

        if (summaryText != null)
        {
            summaryText.color = new Color(0.45f, 1f, 0.55f);
            summaryText.text = $"Оплачено: {total:F2} грн ({fuelNames[index]}, {liters:0} л). Подача дозволена!";
        }

        Debug.Log($"Замовлення прийнято: {fuelNames[index]}, {liters:0} л ({total:F2} грн).");
    }

    public void OnResetForm()
    {
        if (fuelDropdown != null) fuelDropdown.value = 0;
        if (volumeSlider != null) volumeSlider.value = 20f;

        UpdateSummary();
        Debug.Log("Форму термінала АЗС скинуто.");
    }
}