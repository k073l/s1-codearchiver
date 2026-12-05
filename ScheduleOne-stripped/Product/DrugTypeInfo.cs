using System;
using UnityEngine;
using UnityEngine.Localization;

namespace ScheduleOne.Product;
[Serializable]
public struct DrugTypeInfo
{
    [SerializeField]
    private EDrugType _drugType;
    [SerializeField]
    private LocalizedString _commonName;
    [SerializeField]
    private LocalizedString _streetName;
    [SerializeField]
    private LocalizedString _formalName;
    [SerializeField]
    private Color _color;
    public EDrugType DrugType => _drugType;
    public string Name => _commonName.GetLocalizedString();
    public string StreetName => _streetName.GetLocalizedString();
    public string FormalName => _formalName.GetLocalizedString();
    public Color Color => _color;
}