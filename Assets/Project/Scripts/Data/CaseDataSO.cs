using System.Collections.Generic;
using UnityEngine;

namespace MestreDoPC
{
    [CreateAssetMenu(menuName = "MestreDoPC/Components/Case")]
    public class CaseDataSO : ComponentDataSO
    {
        [Tooltip("Maior placa-mãe que cabe. Formatos menores também cabem.")]
        public FormFactor maxFormFactor = FormFactor.ATX;

        public override ComponentCategory Category => ComponentCategory.Case;
        public override string SpecsSummary => $"Placas-mãe: {FittingBoards}";

        // Enum do maior para o menor: ATX, MicroATX, MiniITX.
        public bool Fits(FormFactor board) => board >= maxFormFactor;

        private string FittingBoards => maxFormFactor switch
        {
            FormFactor.ATX      => "ATX, MicroATX e MiniITX",
            FormFactor.MicroATX => "MicroATX e MiniITX",
            _                   => "só MiniITX"
        };

        public override IEnumerable<(string label, string value)> SpecSheet()
        {
            yield return ("Placas-mãe que cabem", FittingBoards);
        }
    }
}
