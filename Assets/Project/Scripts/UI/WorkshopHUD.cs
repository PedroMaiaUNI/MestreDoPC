using System.Collections;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;

namespace MestreDoPC
{
    public class WorkshopHUD : Singleton<WorkshopHUD>
    {
        [SerializeField] private TMP_Text messageText;
        [SerializeField] private TMP_Text issuesText;
        [SerializeField] private TMP_Text videoText;
        [SerializeField] private float messageDuration = 3f;

        private Coroutine messageRoutine;

        private void Start()
        {
            messageText.text = "";
            issuesText.text = "";
            if (videoText != null) videoText.text = "";
            BuildManager.Instance.OnBuildChanged += HandleBuildChanged;
            if (TrayManager.Instance != null) TrayManager.Instance.OnChanged += RefreshIssues;
        }

        private void OnDestroy()
        {
            if (BuildManager.Instance != null) BuildManager.Instance.OnBuildChanged -= HandleBuildChanged;
            if (TrayManager.Instance != null) TrayManager.Instance.OnChanged -= RefreshIssues;
        }

        public void ShowMessage(string message)
        {
            if (messageRoutine != null) StopCoroutine(messageRoutine);
            messageRoutine = StartCoroutine(MessageRoutine(message));
        }

        private IEnumerator MessageRoutine(string message)
        {
            messageText.text = message;
            bool isLong = SaveManager.Instance != null && SaveManager.Instance.Data.longMessages;
            yield return new WaitForSeconds(isLong ? messageDuration * 2f : messageDuration);
            messageText.text = "";
        }

        private void HandleBuildChanged(PcBuild build, CompatibilityReport report)
        {
            UpdateVideoText(build);
            RefreshIssues();
        }

        // Na loja, confere tudo o que foi comprado; na bancada, só o que está instalado.
        public void RefreshIssues()
        {
            if (!DifficultyRules.ShowLiveIssues) { issuesText.text = ""; return; }

            var sb = new StringBuilder();
            var build = BuildManager.Instance.Build;
            var issues = BuildManager.Instance.Report.Issues;
            if (WorkshopFlow.InShop)
            {
                build = PartFitFilter.CurrentParts();
                issues = CompatibilityChecker.Validate(build).Issues.Where(i => i.Severity == IssueSeverity.Warning).ToList();
                foreach (var message in PartFitFilter.OwnedConflicts())
                    sb.AppendLine($"<color=#FF5555>• {message}</color>");
            }
            foreach (var i in issues)
            {
                string color = i.Severity == IssueSeverity.Error ? "#FF5555" : "#FFD24D";
                sb.AppendLine($"<color={color}>• {i.Message}</color>");
            }

            var missing = CompatibilityChecker.MissingParts(build);
            if (missing.Length > 0)
                sb.AppendLine($"<color=#AAAAAA>Falta: {string.Join(", ", missing)}</color>");

            issuesText.text = sb.ToString();
        }

        private void UpdateVideoText(PcBuild build)
        {
            if (videoText == null) return;
            if (!DifficultyRules.ShowVideoStatus || build.cpu == null) { videoText.text = ""; return; }

            if (build.gpu != null)
            {
                videoText.text = build.cpu.hasIntegratedGraphics
                    ? $"Vídeo: <b>{build.gpu.DisplayName}</b>\n<size=75%><color=#AAAAAA>gráficos integrados desativados</color></size>"
                    : $"Vídeo: <b>{build.gpu.DisplayName}</b>";
            }
            else if (build.cpu.hasIntegratedGraphics)
            {
                videoText.text = $"Vídeo: <b>{build.VideoDescription}</b>\n<size=75%><color=#AAAAAA>sem placa de vídeo dedicada</color></size>";
            }
            else
            {
                videoText.text = "<color=#FF8888>Sem saída de vídeo</color>\n<size=75%><color=#AAAAAA>esta CPU não tem vídeo integrado</color></size>";
            }
        }
    }
}
