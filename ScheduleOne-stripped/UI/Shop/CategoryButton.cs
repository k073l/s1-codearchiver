using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ScheduleOne.UI.Shop;
public class CategoryButton : MonoBehaviour
{
    public EShopCategory Category;
    [SerializeField]
    private Button button;
    [SerializeField]
    private TextMeshProUGUI buttonText;
    private ShopInterface _shop;
    public bool isSelected { get; protected set; }

    private void Awake();
    private void Start();
    private void Clicked();
    public void Deselect();
    public void Select();
    private void RefreshUI();
}