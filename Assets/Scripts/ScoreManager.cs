using System;
using System.Text;
using TMPro;
using UnityEngine;

namespace CSSD.PPETrainingVR
{
    /// <summary>
    /// Records attempts, timing, and final feedback. Attach this to an empty scene object
    /// named ScoreManager and wire the result UI text fields in the Inspector.
    /// </summary>
    public sealed class ScoreManager : MonoBehaviour
    {
        [Header("Result UI")]
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TMP_Text donningAccuracyText;
        [SerializeField] private TMP_Text doffingAccuracyText;
        [SerializeField] private TMP_Text errorCountText;
        [SerializeField] private TMP_Text totalTimeText;
        [SerializeField] private TMP_Text totalScoreText;
        [SerializeField] private TMP_Text suggestionText;

        private int donningAttempts;
        private int donningCorrect;
        private int doffingAttempts;
        private int doffingCorrect;
        private int errorCount;
        private float startedAt;
        private float elapsedSeconds;
        private bool timerRunning;

        public void ResetScore()
        {
            donningAttempts = 0;
            donningCorrect = 0;
            doffingAttempts = 0;
            doffingCorrect = 0;
            errorCount = 0;
            elapsedSeconds = 0f;
            timerRunning = false;

            if (resultPanel != null)
            {
                resultPanel.SetActive(false);
            }
        }

        public void StartTimer()
        {
            ResetScore();
            startedAt = Time.time;
            timerRunning = true;
        }

        public void StopTimer()
        {
            if (!timerRunning)
            {
                return;
            }

            elapsedSeconds = Mathf.Max(0f, Time.time - startedAt);
            timerRunning = false;
        }

        public void RecordDonningStep(bool isCorrect)
        {
            donningAttempts++;

            if (isCorrect)
            {
                donningCorrect++;
            }
            else
            {
                errorCount++;
            }
        }

        public void RecordDoffingStep(bool isCorrect)
        {
            doffingAttempts++;

            if (isCorrect)
            {
                doffingCorrect++;
            }
            else
            {
                errorCount++;
            }
        }

        public TrainingScoreResult BuildResult()
        {
            float currentElapsed = timerRunning ? Mathf.Max(0f, Time.time - startedAt) : elapsedSeconds;
            float donningAccuracy = CalculateAccuracy(donningCorrect, donningAttempts);
            float doffingAccuracy = CalculateAccuracy(doffingCorrect, doffingAttempts);

            int accuracyScore = Mathf.RoundToInt((donningAccuracy + doffingAccuracy) * 40f);
            int timeBonus = Mathf.Clamp(Mathf.RoundToInt(20f - currentElapsed / 30f), 0, 20);
            int errorPenalty = Mathf.Clamp(errorCount * 3, 0, 20);
            int totalScore = Mathf.Clamp(accuracyScore + timeBonus - errorPenalty, 0, 100);

            return new TrainingScoreResult(
                donningAccuracy,
                doffingAccuracy,
                errorCount,
                currentElapsed,
                totalScore,
                BuildSuggestion(donningAccuracy, doffingAccuracy, errorCount, currentElapsed, totalScore));
        }

        public void ShowResult()
        {
            StopTimer();
            TrainingScoreResult result = BuildResult();

            SetText(donningAccuracyText, $"{result.DonningAccuracy:P0}");
            SetText(doffingAccuracyText, $"{result.DoffingAccuracy:P0}");
            SetText(errorCountText, result.ErrorCount.ToString());
            SetText(totalTimeText, FormatTime(result.TotalSeconds));
            SetText(totalScoreText, result.TotalScore.ToString());
            SetText(suggestionText, result.Suggestion);

            if (resultPanel != null)
            {
                resultPanel.SetActive(true);
            }
        }

        private static float CalculateAccuracy(int correct, int attempts)
        {
            if (attempts <= 0)
            {
                return 0f;
            }

            return Mathf.Clamp01((float)correct / attempts);
        }

        private static void SetText(TMP_Text target, string value)
        {
            if (target != null)
            {
                target.text = value;
            }
        }

        private static string FormatTime(float seconds)
        {
            TimeSpan time = TimeSpan.FromSeconds(seconds);
            return $"{time.Minutes:00}:{time.Seconds:00}";
        }

        private static string BuildSuggestion(
            float donningAccuracy,
            float doffingAccuracy,
            int errors,
            float seconds,
            int totalScore)
        {
            if (errors == 0 && totalScore >= 90)
            {
                return "流程掌握良好。建议继续进行限时复训，并结合科室 SOP 进行岗位化考核。";
            }

            StringBuilder builder = new StringBuilder();

            if (donningAccuracy < 0.8f)
            {
                builder.Append("穿戴顺序仍需强化，建议先复习圆帽、口罩、面屏、手套、隔离衣、专用鞋的适用场景与前后关系。");
            }

            if (doffingAccuracy < 0.8f)
            {
                if (builder.Length > 0)
                {
                    builder.AppendLine();
                }

                builder.Append("脱卸步骤存在污染风险，建议重点练习从污染面到清洁面的判断，并由带教老师复核。");
            }

            if (errors > 0)
            {
                if (builder.Length > 0)
                {
                    builder.AppendLine();
                }

                builder.Append($"本次共出现 {errors} 个错误步骤，建议针对错误步骤进行单项重复训练。");
            }

            if (seconds > 300f)
            {
                if (builder.Length > 0)
                {
                    builder.AppendLine();
                }

                builder.Append("总用时较长，建议在保证正确性的前提下进行分段计时训练。");
            }

            return builder.Length == 0 ? "建议继续完成完整流程复训，并结合实际院感要求校准步骤。" : builder.ToString();
        }
    }

    [Serializable]
    public sealed class TrainingScoreResult
    {
        public TrainingScoreResult(
            float donningAccuracy,
            float doffingAccuracy,
            int errorCount,
            float totalSeconds,
            int totalScore,
            string suggestion)
        {
            DonningAccuracy = donningAccuracy;
            DoffingAccuracy = doffingAccuracy;
            ErrorCount = errorCount;
            TotalSeconds = totalSeconds;
            TotalScore = totalScore;
            Suggestion = suggestion;
        }

        public float DonningAccuracy { get; }
        public float DoffingAccuracy { get; }
        public int ErrorCount { get; }
        public float TotalSeconds { get; }
        public int TotalScore { get; }
        public string Suggestion { get; }
    }
}
