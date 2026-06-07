using System.Collections.Generic;
using UnityEngine;

namespace MidwifeClinic.Clinical
{
    [CreateAssetMenu(menuName = "Midwife Clinic/Case Catalog", fileName = "CaseCatalog")]
    public sealed class CaseCatalog : ScriptableObject
    {
        [SerializeField] private List<ClinicalCase> cases = new();

        public IReadOnlyList<ClinicalCase> Cases => cases;

        public ClinicalCase GetRandomCase()
        {
            if (cases == null || cases.Count == 0)
            {
                return null;
            }

            return cases[Random.Range(0, cases.Count)];
        }

        public void ReplaceAll(IEnumerable<ClinicalCase> newCases)
        {
            cases.Clear();
            cases.AddRange(newCases);
        }
    }
}
