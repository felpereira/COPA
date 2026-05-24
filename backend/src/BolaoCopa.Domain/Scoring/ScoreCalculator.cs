using BolaoCopa.Domain.Enums;

namespace BolaoCopa.Domain.Scoring;

public sealed class ScoreCalculator
{
    public int CalculateScore(
        int homeGoalsPrediction,
        int awayGoalsPrediction,
        int homeGoalsResult,
        int awayGoalsResult,
        Stage stage)
    {
        validateGoals(homeGoalsPrediction, nameof(homeGoalsPrediction));
        validateGoals(awayGoalsPrediction, nameof(awayGoalsPrediction));
        validateGoals(homeGoalsResult, nameof(homeGoalsResult));
        validateGoals(awayGoalsResult, nameof(awayGoalsResult));

        if (!Enum.IsDefined(stage))
        {
            throw new ArgumentOutOfRangeException(nameof(stage), stage, "Stage is not supported.");
        }

        var baseScore = calculateBaseScore(
            homeGoalsPrediction,
            awayGoalsPrediction,
            homeGoalsResult,
            awayGoalsResult);

        return baseScore * getMultiplier(stage);
    }

    private static int calculateBaseScore(
        int homeGoalsPrediction,
        int awayGoalsPrediction,
        int homeGoalsResult,
        int awayGoalsResult)
    {
        if (homeGoalsPrediction == homeGoalsResult && awayGoalsPrediction == awayGoalsResult)
        {
            return 5;
        }

        if (getOutcome(homeGoalsPrediction, awayGoalsPrediction) == getOutcome(homeGoalsResult, awayGoalsResult))
        {
            return 2;
        }

        var matchedHomeGoals = homeGoalsPrediction == homeGoalsResult;
        var matchedAwayGoals = awayGoalsPrediction == awayGoalsResult;

        return matchedHomeGoals ^ matchedAwayGoals ? 1 : 0;
    }

    private static MatchOutcome getOutcome(int homeGoals, int awayGoals)
    {
        if (homeGoals > awayGoals)
        {
            return MatchOutcome.HomeWin;
        }

        if (awayGoals > homeGoals)
        {
            return MatchOutcome.AwayWin;
        }

        return MatchOutcome.Draw;
    }

    private static int getMultiplier(Stage stage)
    {
        return stage switch
        {
            Stage.Groups => 1,
            Stage.RoundOf16 => 1,
            Stage.QuarterFinals => 1,
            Stage.SemiFinals => 1,
            Stage.Final => 1,
            _ => throw new ArgumentOutOfRangeException(nameof(stage), stage, "Stage is not supported.")
        };
    }

    private static void validateGoals(int goals, string parameterName)
    {
        if (goals < 0)
        {
            throw new ArgumentOutOfRangeException(parameterName, goals, "Goals cannot be negative.");
        }
    }

    private enum MatchOutcome
    {
        HomeWin,
        AwayWin,
        Draw
    }
}
