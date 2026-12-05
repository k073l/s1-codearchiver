using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ScheduleOne.UI;
[Serializable]
public class DialogueChoiceButton : MonoBehaviour
{
    private const float MaxErrorLabelWidth;
    [SerializeField]
    private Button _button;
    [SerializeField]
    private TextMeshProUGUI _label;
    [SerializeField]
    private UISelectable _uiSelectable;
    [SerializeField]
    private TextMeshProUGUI _inputLabel;
    [SerializeField]
    private TextMeshProUGUI _errorLabel;
    [SerializeField]
    private GameObject _blocker;
    [SerializeField]
    private CanvasGroup _canvasGroup;
    [SerializeField]
    private LayoutElement _errorLabelLayout;
    public UISelectable UISelectable => _uiSelectable;
    public Button Button => _button;

    public void SetChoiceText(string text);
    public void SetChoiceValid(bool valid, string notPossibleText = "");
    public void SetInputIndex(int index);
    public void SetAlpha(float alpha);
    public void SetInputLabelVisible(bool visible);
}