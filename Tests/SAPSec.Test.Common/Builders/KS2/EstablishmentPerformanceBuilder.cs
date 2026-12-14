using SAPSec.Data.Dto.KS2.Performance;

namespace SAPSec.Test.Common.Builders.KS2;

public class EstablishmentPerformanceBuilder(string urn)
{
    string RwmExpected_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Reading_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Reading_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Reading_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Writing_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Writing_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Writing_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Maths_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Maths_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Maths_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Reading_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Reading_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Reading_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Writing_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Writing_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Writing_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Maths_Tot_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Maths_Tot_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Maths_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_Tot_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_Tot_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_Tot_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_Tot_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_Tot_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_Tot_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_Tot_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_Tot_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_Tot_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Boy_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Boy_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Boy_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Grl_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Grl_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Grl_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Dis_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Dis_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_NDi_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_NDi_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_NDi_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_EAL_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_EAL_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_EAL_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_NMo_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_NMo_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_NMo_Cohort_Est_Previous2_Num = string.Empty;
    string RwmExpected_Writing_Dis_Cohort_Est_Current_Num = string.Empty;
    string RwmExpected_Writing_Dis_Cohort_Est_Previous_Num = string.Empty;
    string RwmExpected_Writing_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Writing_Dis_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Writing_Dis_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Writing_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Boy_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Boy_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Boy_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Grl_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Grl_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Grl_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_Dis_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_Dis_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_NDi_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_NDi_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_NDi_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_EAL_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_EAL_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_EAL_Cohort_Est_Previous2_Num = string.Empty;
    string RwmHigher_NMo_Cohort_Est_Current_Num = string.Empty;
    string RwmHigher_NMo_Cohort_Est_Previous_Num = string.Empty;
    string RwmHigher_NMo_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_Boy_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_Boy_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_Boy_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_Grl_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_Grl_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_Grl_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_Dis_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_Dis_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_NDi_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_NDi_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_NDi_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_EAL_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_EAL_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_EAL_Cohort_Est_Previous2_Num = string.Empty;
    string GpsExpected_NMo_Cohort_Est_Current_Num = string.Empty;
    string GpsExpected_NMo_Cohort_Est_Previous_Num = string.Empty;
    string GpsExpected_NMo_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_Boy_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_Boy_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_Boy_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_Grl_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_Grl_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_Grl_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_Dis_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_Dis_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_NDi_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_NDi_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_NDi_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_EAL_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_EAL_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_EAL_Cohort_Est_Previous2_Num = string.Empty;
    string GpsHigher_NMo_Cohort_Est_Current_Num = string.Empty;
    string GpsHigher_NMo_Cohort_Est_Previous_Num = string.Empty;
    string GpsHigher_NMo_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_Boy_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_Boy_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_Boy_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_Grl_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_Grl_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_Grl_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_Dis_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_Dis_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_NDi_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_NDi_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_NDi_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_EAL_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_EAL_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_EAL_Cohort_Est_Previous2_Num = string.Empty;
    string ReadingScaledScore_NMo_Cohort_Est_Current_Num = string.Empty;
    string ReadingScaledScore_NMo_Cohort_Est_Previous_Num = string.Empty;
    string ReadingScaledScore_NMo_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_Boy_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_Boy_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_Boy_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_Grl_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_Grl_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_Grl_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_Dis_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_Dis_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_Dis_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_NDi_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_NDi_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_NDi_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_EAL_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_EAL_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_EAL_Cohort_Est_Previous2_Num = string.Empty;
    string MathsScaledScore_NMo_Cohort_Est_Current_Num = string.Empty;
    string MathsScaledScore_NMo_Cohort_Est_Previous_Num = string.Empty;
    string MathsScaledScore_NMo_Cohort_Est_Previous2_Num = string.Empty;

    public EstablishmentPerformanceBuilder WithRwmExpected(string current, string prev, string prev2)
    {
        RwmExpected_Tot_Cohort_Est_Current_Num = current;
        RwmExpected_Tot_Cohort_Est_Previous_Num = prev;
        RwmExpected_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedReading(string current, string prev, string prev2)
    {
        RwmExpected_Reading_Tot_Cohort_Est_Current_Num = current;
        RwmExpected_Reading_Tot_Cohort_Est_Previous_Num = prev;
        RwmExpected_Reading_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedWriting(string current, string prev, string prev2)
    {
        RwmExpected_Writing_Tot_Cohort_Est_Current_Num = current;
        RwmExpected_Writing_Tot_Cohort_Est_Previous_Num = prev;
        RwmExpected_Writing_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedMaths(string current, string prev, string prev2)
    {
        RwmExpected_Maths_Tot_Cohort_Est_Current_Num = current;
        RwmExpected_Maths_Tot_Cohort_Est_Previous_Num = prev;
        RwmExpected_Maths_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigher(string current, string prev, string prev2)
    {
        RwmHigher_Tot_Cohort_Est_Current_Num = current;
        RwmHigher_Tot_Cohort_Est_Previous_Num = prev;
        RwmHigher_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherReading(string current, string prev, string prev2)
    {
        RwmHigher_Reading_Tot_Cohort_Est_Current_Num = current;
        RwmHigher_Reading_Tot_Cohort_Est_Previous_Num = prev;
        RwmHigher_Reading_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherWriting(string current, string prev, string prev2)
    {
        RwmHigher_Writing_Tot_Cohort_Est_Current_Num = current;
        RwmHigher_Writing_Tot_Cohort_Est_Previous_Num = prev;
        RwmHigher_Writing_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherMaths(string current, string prev, string prev2)
    {
        RwmHigher_Maths_Tot_Cohort_Est_Current_Num = current;
        RwmHigher_Maths_Tot_Cohort_Est_Previous_Num = prev;
        RwmHigher_Maths_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScore(string current, string prev, string prev2)
    {
        ReadingScaledScore_Tot_Cohort_Est_Current_Num = current;
        ReadingScaledScore_Tot_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScore(string current, string prev, string prev2)
    {
        MathsScaledScore_Tot_Cohort_Est_Current_Num = current;
        MathsScaledScore_Tot_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpected(string current, string prev, string prev2)
    {
        GpsExpected_Tot_Cohort_Est_Current_Num = current;
        GpsExpected_Tot_Cohort_Est_Previous_Num = prev;
        GpsExpected_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigher(string current, string prev, string prev2)
    {
        GpsHigher_Tot_Cohort_Est_Current_Num = current;
        GpsHigher_Tot_Cohort_Est_Previous_Num = prev;
        GpsHigher_Tot_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedBoys(string current, string prev, string prev2)
    {
        RwmExpected_Boy_Cohort_Est_Current_Num = current;
        RwmExpected_Boy_Cohort_Est_Previous_Num = prev;
        RwmExpected_Boy_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedGirls(string current, string prev, string prev2)
    {
        RwmExpected_Grl_Cohort_Est_Current_Num = current;
        RwmExpected_Grl_Cohort_Est_Previous_Num = prev;
        RwmExpected_Grl_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedDisadvantaged(string current, string prev, string prev2)
    {
        RwmExpected_Dis_Cohort_Est_Current_Num = current;
        RwmExpected_Dis_Cohort_Est_Previous_Num = prev;
        RwmExpected_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedNonDisadvantaged(string current, string prev, string prev2)
    {
        RwmExpected_NDi_Cohort_Est_Current_Num = current;
        RwmExpected_NDi_Cohort_Est_Previous_Num = prev;
        RwmExpected_NDi_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedEal(string current, string prev, string prev2)
    {
        RwmExpected_EAL_Cohort_Est_Current_Num = current;
        RwmExpected_EAL_Cohort_Est_Previous_Num = prev;
        RwmExpected_EAL_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedNonMobile(string current, string prev, string prev2)
    {
        RwmExpected_NMo_Cohort_Est_Current_Num = current;
        RwmExpected_NMo_Cohort_Est_Previous_Num = prev;
        RwmExpected_NMo_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmExpectedWritingDisadvantaged(string current, string prev, string prev2)
    {
        RwmExpected_Writing_Dis_Cohort_Est_Current_Num = current;
        RwmExpected_Writing_Dis_Cohort_Est_Previous_Num = prev;
        RwmExpected_Writing_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }
    public EstablishmentPerformanceBuilder WithRwmHigherWritingDisadvantaged(string current, string prev, string prev2)
    {
        RwmHigher_Writing_Dis_Cohort_Est_Current_Num = current;
        RwmHigher_Writing_Dis_Cohort_Est_Previous_Num = prev;
        RwmHigher_Writing_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherBoys(string current, string prev, string prev2)
    {
        RwmHigher_Boy_Cohort_Est_Current_Num = current;
        RwmHigher_Boy_Cohort_Est_Previous_Num = prev;
        RwmHigher_Boy_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherGirls(string current, string prev, string prev2)
    {
        RwmHigher_Grl_Cohort_Est_Current_Num = current;
        RwmHigher_Grl_Cohort_Est_Previous_Num = prev;
        RwmHigher_Grl_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherDisadvantaged(string current, string prev, string prev2)
    {
        RwmHigher_Dis_Cohort_Est_Current_Num = current;
        RwmHigher_Dis_Cohort_Est_Previous_Num = prev;
        RwmHigher_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherNonDisadvantaged(string current, string prev, string prev2)
    {
        RwmHigher_NDi_Cohort_Est_Current_Num = current;
        RwmHigher_NDi_Cohort_Est_Previous_Num = prev;
        RwmHigher_NDi_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherEal(string current, string prev, string prev2)
    {
        RwmHigher_EAL_Cohort_Est_Current_Num = current;
        RwmHigher_EAL_Cohort_Est_Previous_Num = prev;
        RwmHigher_EAL_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithRwmHigherNonMobile(string current, string prev, string prev2)
    {
        RwmHigher_NMo_Cohort_Est_Current_Num = current;
        RwmHigher_NMo_Cohort_Est_Previous_Num = prev;
        RwmHigher_NMo_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpectedBoys(string current, string prev, string prev2)
    {
        GpsExpected_Boy_Cohort_Est_Current_Num = current;
        GpsExpected_Boy_Cohort_Est_Previous_Num = prev;
        GpsExpected_Boy_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpectedGirls(string current, string prev, string prev2)
    {
        GpsExpected_Grl_Cohort_Est_Current_Num = current;
        GpsExpected_Grl_Cohort_Est_Previous_Num = prev;
        GpsExpected_Grl_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpectedDisadvantaged(string current, string prev, string prev2)
    {
        GpsExpected_Dis_Cohort_Est_Current_Num = current;
        GpsExpected_Dis_Cohort_Est_Previous_Num = prev;
        GpsExpected_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpectedNonDisadvantaged(string current, string prev, string prev2)
    {
        GpsExpected_NDi_Cohort_Est_Current_Num = current;
        GpsExpected_NDi_Cohort_Est_Previous_Num = prev;
        GpsExpected_NDi_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpectedEal(string current, string prev, string prev2)
    {
        GpsExpected_EAL_Cohort_Est_Current_Num = current;
        GpsExpected_EAL_Cohort_Est_Previous_Num = prev;
        GpsExpected_EAL_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsExpectedNonMobile(string current, string prev, string prev2)
    {
        GpsExpected_NMo_Cohort_Est_Current_Num = current;
        GpsExpected_NMo_Cohort_Est_Previous_Num = prev;
        GpsExpected_NMo_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigherBoys(string current, string prev, string prev2)
    {
        GpsHigher_Boy_Cohort_Est_Current_Num = current;
        GpsHigher_Boy_Cohort_Est_Previous_Num = prev;
        GpsHigher_Boy_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigherGirls(string current, string prev, string prev2)
    {
        GpsHigher_Grl_Cohort_Est_Current_Num = current;
        GpsHigher_Grl_Cohort_Est_Previous_Num = prev;
        GpsHigher_Grl_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigherDisadvantaged(string current, string prev, string prev2)
    {
        GpsHigher_Dis_Cohort_Est_Current_Num = current;
        GpsHigher_Dis_Cohort_Est_Previous_Num = prev;
        GpsHigher_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigherNonDisadvantaged(string current, string prev, string prev2)
    {
        GpsHigher_NDi_Cohort_Est_Current_Num = current;
        GpsHigher_NDi_Cohort_Est_Previous_Num = prev;
        GpsHigher_NDi_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigherEal(string current, string prev, string prev2)
    {
        GpsHigher_EAL_Cohort_Est_Current_Num = current;
        GpsHigher_EAL_Cohort_Est_Previous_Num = prev;
        GpsHigher_EAL_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithGpsHigherNonMobile(string current, string prev, string prev2)
    {
        GpsHigher_NMo_Cohort_Est_Current_Num = current;
        GpsHigher_NMo_Cohort_Est_Previous_Num = prev;
        GpsHigher_NMo_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScoreBoys(string current, string prev, string prev2)
    {
        ReadingScaledScore_Boy_Cohort_Est_Current_Num = current;
        ReadingScaledScore_Boy_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_Boy_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScoreGirls(string current, string prev, string prev2)
    {
        ReadingScaledScore_Grl_Cohort_Est_Current_Num = current;
        ReadingScaledScore_Grl_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_Grl_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScoreDisadvantaged(string current, string prev, string prev2)
    {
        ReadingScaledScore_Dis_Cohort_Est_Current_Num = current;
        ReadingScaledScore_Dis_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScoreNonDisadvantaged(string current, string prev, string prev2)
    {
        ReadingScaledScore_NDi_Cohort_Est_Current_Num = current;
        ReadingScaledScore_NDi_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_NDi_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScoreEal(string current, string prev, string prev2)
    {
        ReadingScaledScore_EAL_Cohort_Est_Current_Num = current;
        ReadingScaledScore_EAL_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_EAL_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithReadingScaledScoreNonMobile(string current, string prev, string prev2)
    {
        ReadingScaledScore_NMo_Cohort_Est_Current_Num = current;
        ReadingScaledScore_NMo_Cohort_Est_Previous_Num = prev;
        ReadingScaledScore_NMo_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScoreBoys(string current, string prev, string prev2)
    {
        MathsScaledScore_Boy_Cohort_Est_Current_Num = current;
        MathsScaledScore_Boy_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_Boy_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScoreGirls(string current, string prev, string prev2)
    {
        MathsScaledScore_Grl_Cohort_Est_Current_Num = current;
        MathsScaledScore_Grl_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_Grl_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScoreDisadvantaged(string current, string prev, string prev2)
    {
        MathsScaledScore_Dis_Cohort_Est_Current_Num = current;
        MathsScaledScore_Dis_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_Dis_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScoreNonDisadvantaged(string current, string prev, string prev2)
    {
        MathsScaledScore_NDi_Cohort_Est_Current_Num = current;
        MathsScaledScore_NDi_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_NDi_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScoreEal(string current, string prev, string prev2)
    {
        MathsScaledScore_EAL_Cohort_Est_Current_Num = current;
        MathsScaledScore_EAL_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_EAL_Cohort_Est_Previous2_Num = prev2;

        return this;
    }

    public EstablishmentPerformanceBuilder WithMathsScaledScoreNonMobile(string current, string prev, string prev2)
    {
        MathsScaledScore_NMo_Cohort_Est_Current_Num = current;
        MathsScaledScore_NMo_Cohort_Est_Previous_Num = prev;
        MathsScaledScore_NMo_Cohort_Est_Previous2_Num = prev2;

        return this;
    }
    // KS2 progress measures. Set by property name because the data classes are generated from the data map.
    private readonly List<(string Property, string Value)> _progressValues = [];

    /// <summary>Progress score for all pupils. <paramref name="subject"/> is Reading, Writing or Maths.</summary>
    public EstablishmentPerformanceBuilder WithProgress(string subject, string current, string prev = "", string prev2 = "") =>
        WithYears($"{subject}Progress_Tot_Cohort_Est", current, prev, prev2);

    /// <summary>Progress score for a pupil characteristic, e.g. ("Reading", "Boy"). Codes: Tot, Boy, Grl, Dis, NDi, EAL, NMo, HPA, MPA, LPA.</summary>
    public EstablishmentPerformanceBuilder WithProgressFor(string subject, string characteristic, string current, string prev = "", string prev2 = "") =>
        WithYears($"{subject}Progress_{characteristic}_Cohort_Est", current, prev, prev2);

    public EstablishmentPerformanceBuilder WithEligiblePupils(string current, string prev = "", string prev2 = "") =>
        WithYears("EligiblePupils_Tot_Cohort_Est", current, prev, prev2);

    /// <summary>Eligible pupils for a pupil characteristic code (Boy, Grl, Dis, NDi, EAL, NMo, HPA, MPA, LPA).</summary>
    public EstablishmentPerformanceBuilder WithEligiblePupilsFor(string characteristic, string current, string prev = "", string prev2 = "") =>
        WithYears($"EligiblePupils_{characteristic}_Cohort_Est", current, prev, prev2);

    /// <summary>Proportion of pupils included in the progress measure. <paramref name="subject"/> is Reading, Writing or Maths.</summary>
    public EstablishmentPerformanceBuilder WithProgressIncluded(string subject, string current, string prev = "", string prev2 = "") =>
        WithYears($"{subject}Included_Tot_Cohort_Est", current, prev, prev2);

    private EstablishmentPerformanceBuilder WithYears(string prefix, string current, string prev, string prev2)
    {
        _progressValues.Add(($"{prefix}_Current_Num", current));
        _progressValues.Add(($"{prefix}_Previous_Num", prev));
        _progressValues.Add(($"{prefix}_Previous2_Num", prev2));
        return this;
    }

    public EstablishmentPerformance Build()
    {
        var result = BuildCore();
        foreach (var (property, value) in _progressValues)
        {
            (typeof(EstablishmentPerformance).GetProperty(property)
                ?? throw new InvalidOperationException($"EstablishmentPerformance has no property {property}"))
                .SetValue(result, value);
        }
        return result;
    }

    private EstablishmentPerformance BuildCore() =>
        new()
        {
            Id = urn,
            RwmExpected_Tot_Cohort_Est_Current_Num = RwmExpected_Tot_Cohort_Est_Current_Num,
            RwmExpected_Tot_Cohort_Est_Previous_Num = RwmExpected_Tot_Cohort_Est_Previous_Num,
            RwmExpected_Tot_Cohort_Est_Previous2_Num = RwmExpected_Tot_Cohort_Est_Previous2_Num,
            RwmExpected_Reading_Tot_Cohort_Est_Current_Num = RwmExpected_Reading_Tot_Cohort_Est_Current_Num,
            RwmExpected_Reading_Tot_Cohort_Est_Previous_Num = RwmExpected_Reading_Tot_Cohort_Est_Previous_Num,
            RwmExpected_Reading_Tot_Cohort_Est_Previous2_Num = RwmExpected_Reading_Tot_Cohort_Est_Previous2_Num,
            RwmExpected_Writing_Tot_Cohort_Est_Current_Num = RwmExpected_Writing_Tot_Cohort_Est_Current_Num,
            RwmExpected_Writing_Tot_Cohort_Est_Previous_Num = RwmExpected_Writing_Tot_Cohort_Est_Previous_Num,
            RwmExpected_Writing_Tot_Cohort_Est_Previous2_Num = RwmExpected_Writing_Tot_Cohort_Est_Previous2_Num,
            RwmExpected_Maths_Tot_Cohort_Est_Current_Num = RwmExpected_Maths_Tot_Cohort_Est_Current_Num,
            RwmExpected_Maths_Tot_Cohort_Est_Previous_Num = RwmExpected_Maths_Tot_Cohort_Est_Previous_Num,
            RwmExpected_Maths_Tot_Cohort_Est_Previous2_Num = RwmExpected_Maths_Tot_Cohort_Est_Previous2_Num,
            RwmHigher_Tot_Cohort_Est_Current_Num = RwmHigher_Tot_Cohort_Est_Current_Num,
            RwmHigher_Tot_Cohort_Est_Previous_Num = RwmHigher_Tot_Cohort_Est_Previous_Num,
            RwmHigher_Tot_Cohort_Est_Previous2_Num = RwmHigher_Tot_Cohort_Est_Previous2_Num,
            RwmHigher_Reading_Tot_Cohort_Est_Current_Num = RwmHigher_Reading_Tot_Cohort_Est_Current_Num,
            RwmHigher_Reading_Tot_Cohort_Est_Previous_Num = RwmHigher_Reading_Tot_Cohort_Est_Previous_Num,
            RwmHigher_Reading_Tot_Cohort_Est_Previous2_Num = RwmHigher_Reading_Tot_Cohort_Est_Previous2_Num,
            RwmHigher_Writing_Tot_Cohort_Est_Current_Num = RwmHigher_Writing_Tot_Cohort_Est_Current_Num,
            RwmHigher_Writing_Tot_Cohort_Est_Previous_Num = RwmHigher_Writing_Tot_Cohort_Est_Previous_Num,
            RwmHigher_Writing_Tot_Cohort_Est_Previous2_Num = RwmHigher_Writing_Tot_Cohort_Est_Previous2_Num,
            RwmHigher_Maths_Tot_Cohort_Est_Current_Num = RwmHigher_Maths_Tot_Cohort_Est_Current_Num,
            RwmHigher_Maths_Tot_Cohort_Est_Previous_Num = RwmHigher_Maths_Tot_Cohort_Est_Previous_Num,
            RwmHigher_Maths_Tot_Cohort_Est_Previous2_Num = RwmHigher_Maths_Tot_Cohort_Est_Previous2_Num,
            ReadingScaledScore_Tot_Cohort_Est_Current_Num = ReadingScaledScore_Tot_Cohort_Est_Current_Num,
            ReadingScaledScore_Tot_Cohort_Est_Previous_Num = ReadingScaledScore_Tot_Cohort_Est_Previous_Num,
            ReadingScaledScore_Tot_Cohort_Est_Previous2_Num = ReadingScaledScore_Tot_Cohort_Est_Previous2_Num,
            MathsScaledScore_Tot_Cohort_Est_Current_Num = MathsScaledScore_Tot_Cohort_Est_Current_Num,
            MathsScaledScore_Tot_Cohort_Est_Previous_Num = MathsScaledScore_Tot_Cohort_Est_Previous_Num,
            MathsScaledScore_Tot_Cohort_Est_Previous2_Num = MathsScaledScore_Tot_Cohort_Est_Previous2_Num,
            GpsExpected_Tot_Cohort_Est_Current_Num = GpsExpected_Tot_Cohort_Est_Current_Num,
            GpsExpected_Tot_Cohort_Est_Previous_Num = GpsExpected_Tot_Cohort_Est_Previous_Num,
            GpsExpected_Tot_Cohort_Est_Previous2_Num = GpsExpected_Tot_Cohort_Est_Previous2_Num,
            GpsHigher_Tot_Cohort_Est_Current_Num = GpsHigher_Tot_Cohort_Est_Current_Num,
            GpsHigher_Tot_Cohort_Est_Previous_Num = GpsHigher_Tot_Cohort_Est_Previous_Num,
            GpsHigher_Tot_Cohort_Est_Previous2_Num = GpsHigher_Tot_Cohort_Est_Previous2_Num,
            RwmExpected_Boy_Cohort_Est_Current_Num = RwmExpected_Boy_Cohort_Est_Current_Num,
            RwmExpected_Boy_Cohort_Est_Previous_Num = RwmExpected_Boy_Cohort_Est_Previous_Num,
            RwmExpected_Boy_Cohort_Est_Previous2_Num = RwmExpected_Boy_Cohort_Est_Previous2_Num,
            RwmExpected_Grl_Cohort_Est_Current_Num = RwmExpected_Grl_Cohort_Est_Current_Num,
            RwmExpected_Grl_Cohort_Est_Previous_Num = RwmExpected_Grl_Cohort_Est_Previous_Num,
            RwmExpected_Grl_Cohort_Est_Previous2_Num = RwmExpected_Grl_Cohort_Est_Previous2_Num,
            RwmExpected_Dis_Cohort_Est_Current_Num = RwmExpected_Dis_Cohort_Est_Current_Num,
            RwmExpected_Dis_Cohort_Est_Previous_Num = RwmExpected_Dis_Cohort_Est_Previous_Num,
            RwmExpected_Dis_Cohort_Est_Previous2_Num = RwmExpected_Dis_Cohort_Est_Previous2_Num,
            RwmExpected_NDi_Cohort_Est_Current_Num = RwmExpected_NDi_Cohort_Est_Current_Num,
            RwmExpected_NDi_Cohort_Est_Previous_Num = RwmExpected_NDi_Cohort_Est_Previous_Num,
            RwmExpected_NDi_Cohort_Est_Previous2_Num = RwmExpected_NDi_Cohort_Est_Previous2_Num,
            RwmExpected_EAL_Cohort_Est_Current_Num = RwmExpected_EAL_Cohort_Est_Current_Num,
            RwmExpected_EAL_Cohort_Est_Previous_Num = RwmExpected_EAL_Cohort_Est_Previous_Num,
            RwmExpected_EAL_Cohort_Est_Previous2_Num = RwmExpected_EAL_Cohort_Est_Previous2_Num,
            RwmExpected_NMo_Cohort_Est_Current_Num = RwmExpected_NMo_Cohort_Est_Current_Num,
            RwmExpected_NMo_Cohort_Est_Previous_Num = RwmExpected_NMo_Cohort_Est_Previous_Num,
            RwmExpected_NMo_Cohort_Est_Previous2_Num = RwmExpected_NMo_Cohort_Est_Previous2_Num,
            RwmExpected_Writing_Dis_Cohort_Est_Current_Num = RwmExpected_Writing_Dis_Cohort_Est_Current_Num,
            RwmExpected_Writing_Dis_Cohort_Est_Previous_Num = RwmExpected_Writing_Dis_Cohort_Est_Previous_Num,
            RwmExpected_Writing_Dis_Cohort_Est_Previous2_Num = RwmExpected_Writing_Dis_Cohort_Est_Previous2_Num,
            RwmHigher_Writing_Dis_Cohort_Est_Current_Num = RwmHigher_Writing_Dis_Cohort_Est_Current_Num,
            RwmHigher_Writing_Dis_Cohort_Est_Previous_Num = RwmHigher_Writing_Dis_Cohort_Est_Previous_Num,
            RwmHigher_Writing_Dis_Cohort_Est_Previous2_Num = RwmHigher_Writing_Dis_Cohort_Est_Previous2_Num,
            RwmHigher_Boy_Cohort_Est_Current_Num = RwmHigher_Boy_Cohort_Est_Current_Num,
            RwmHigher_Boy_Cohort_Est_Previous_Num = RwmHigher_Boy_Cohort_Est_Previous_Num,
            RwmHigher_Boy_Cohort_Est_Previous2_Num = RwmHigher_Boy_Cohort_Est_Previous2_Num,
            RwmHigher_Grl_Cohort_Est_Current_Num = RwmHigher_Grl_Cohort_Est_Current_Num,
            RwmHigher_Grl_Cohort_Est_Previous_Num = RwmHigher_Grl_Cohort_Est_Previous_Num,
            RwmHigher_Grl_Cohort_Est_Previous2_Num = RwmHigher_Grl_Cohort_Est_Previous2_Num,
            RwmHigher_Dis_Cohort_Est_Current_Num = RwmHigher_Dis_Cohort_Est_Current_Num,
            RwmHigher_Dis_Cohort_Est_Previous_Num = RwmHigher_Dis_Cohort_Est_Previous_Num,
            RwmHigher_Dis_Cohort_Est_Previous2_Num = RwmHigher_Dis_Cohort_Est_Previous2_Num,
            RwmHigher_NDi_Cohort_Est_Current_Num = RwmHigher_NDi_Cohort_Est_Current_Num,
            RwmHigher_NDi_Cohort_Est_Previous_Num = RwmHigher_NDi_Cohort_Est_Previous_Num,
            RwmHigher_NDi_Cohort_Est_Previous2_Num = RwmHigher_NDi_Cohort_Est_Previous2_Num,
            RwmHigher_EAL_Cohort_Est_Current_Num = RwmHigher_EAL_Cohort_Est_Current_Num,
            RwmHigher_EAL_Cohort_Est_Previous_Num = RwmHigher_EAL_Cohort_Est_Previous_Num,
            RwmHigher_EAL_Cohort_Est_Previous2_Num = RwmHigher_EAL_Cohort_Est_Previous2_Num,
            RwmHigher_NMo_Cohort_Est_Current_Num = RwmHigher_NMo_Cohort_Est_Current_Num,
            RwmHigher_NMo_Cohort_Est_Previous_Num = RwmHigher_NMo_Cohort_Est_Previous_Num,
            RwmHigher_NMo_Cohort_Est_Previous2_Num = RwmHigher_NMo_Cohort_Est_Previous2_Num,
            GpsExpected_Boy_Cohort_Est_Current_Num = GpsExpected_Boy_Cohort_Est_Current_Num,
            GpsExpected_Boy_Cohort_Est_Previous_Num = GpsExpected_Boy_Cohort_Est_Previous_Num,
            GpsExpected_Boy_Cohort_Est_Previous2_Num = GpsExpected_Boy_Cohort_Est_Previous2_Num,
            GpsExpected_Grl_Cohort_Est_Current_Num = GpsExpected_Grl_Cohort_Est_Current_Num,
            GpsExpected_Grl_Cohort_Est_Previous_Num = GpsExpected_Grl_Cohort_Est_Previous_Num,
            GpsExpected_Grl_Cohort_Est_Previous2_Num = GpsExpected_Grl_Cohort_Est_Previous2_Num,
            GpsExpected_Dis_Cohort_Est_Current_Num = GpsExpected_Dis_Cohort_Est_Current_Num,
            GpsExpected_Dis_Cohort_Est_Previous_Num = GpsExpected_Dis_Cohort_Est_Previous_Num,
            GpsExpected_Dis_Cohort_Est_Previous2_Num = GpsExpected_Dis_Cohort_Est_Previous2_Num,
            GpsExpected_NDi_Cohort_Est_Current_Num = GpsExpected_NDi_Cohort_Est_Current_Num,
            GpsExpected_NDi_Cohort_Est_Previous_Num = GpsExpected_NDi_Cohort_Est_Previous_Num,
            GpsExpected_NDi_Cohort_Est_Previous2_Num = GpsExpected_NDi_Cohort_Est_Previous2_Num,
            GpsExpected_EAL_Cohort_Est_Current_Num = GpsExpected_EAL_Cohort_Est_Current_Num,
            GpsExpected_EAL_Cohort_Est_Previous_Num = GpsExpected_EAL_Cohort_Est_Previous_Num,
            GpsExpected_EAL_Cohort_Est_Previous2_Num = GpsExpected_EAL_Cohort_Est_Previous2_Num,
            GpsExpected_NMo_Cohort_Est_Current_Num = GpsExpected_NMo_Cohort_Est_Current_Num,
            GpsExpected_NMo_Cohort_Est_Previous_Num = GpsExpected_NMo_Cohort_Est_Previous_Num,
            GpsExpected_NMo_Cohort_Est_Previous2_Num = GpsExpected_NMo_Cohort_Est_Previous2_Num,
            GpsHigher_Boy_Cohort_Est_Current_Num = GpsHigher_Boy_Cohort_Est_Current_Num,
            GpsHigher_Boy_Cohort_Est_Previous_Num = GpsHigher_Boy_Cohort_Est_Previous_Num,
            GpsHigher_Boy_Cohort_Est_Previous2_Num = GpsHigher_Boy_Cohort_Est_Previous2_Num,
            GpsHigher_Grl_Cohort_Est_Current_Num = GpsHigher_Grl_Cohort_Est_Current_Num,
            GpsHigher_Grl_Cohort_Est_Previous_Num = GpsHigher_Grl_Cohort_Est_Previous_Num,
            GpsHigher_Grl_Cohort_Est_Previous2_Num = GpsHigher_Grl_Cohort_Est_Previous2_Num,
            GpsHigher_Dis_Cohort_Est_Current_Num = GpsHigher_Dis_Cohort_Est_Current_Num,
            GpsHigher_Dis_Cohort_Est_Previous_Num = GpsHigher_Dis_Cohort_Est_Previous_Num,
            GpsHigher_Dis_Cohort_Est_Previous2_Num = GpsHigher_Dis_Cohort_Est_Previous2_Num,
            GpsHigher_NDi_Cohort_Est_Current_Num = GpsHigher_NDi_Cohort_Est_Current_Num,
            GpsHigher_NDi_Cohort_Est_Previous_Num = GpsHigher_NDi_Cohort_Est_Previous_Num,
            GpsHigher_NDi_Cohort_Est_Previous2_Num = GpsHigher_NDi_Cohort_Est_Previous2_Num,
            GpsHigher_EAL_Cohort_Est_Current_Num = GpsHigher_EAL_Cohort_Est_Current_Num,
            GpsHigher_EAL_Cohort_Est_Previous_Num = GpsHigher_EAL_Cohort_Est_Previous_Num,
            GpsHigher_EAL_Cohort_Est_Previous2_Num = GpsHigher_EAL_Cohort_Est_Previous2_Num,
            GpsHigher_NMo_Cohort_Est_Current_Num = GpsHigher_NMo_Cohort_Est_Current_Num,
            GpsHigher_NMo_Cohort_Est_Previous_Num = GpsHigher_NMo_Cohort_Est_Previous_Num,
            GpsHigher_NMo_Cohort_Est_Previous2_Num = GpsHigher_NMo_Cohort_Est_Previous2_Num,
            ReadingScaledScore_Boy_Cohort_Est_Current_Num = ReadingScaledScore_Boy_Cohort_Est_Current_Num,
            ReadingScaledScore_Boy_Cohort_Est_Previous_Num = ReadingScaledScore_Boy_Cohort_Est_Previous_Num,
            ReadingScaledScore_Boy_Cohort_Est_Previous2_Num = ReadingScaledScore_Boy_Cohort_Est_Previous2_Num,
            ReadingScaledScore_Grl_Cohort_Est_Current_Num = ReadingScaledScore_Grl_Cohort_Est_Current_Num,
            ReadingScaledScore_Grl_Cohort_Est_Previous_Num = ReadingScaledScore_Grl_Cohort_Est_Previous_Num,
            ReadingScaledScore_Grl_Cohort_Est_Previous2_Num = ReadingScaledScore_Grl_Cohort_Est_Previous2_Num,
            ReadingScaledScore_Dis_Cohort_Est_Current_Num = ReadingScaledScore_Dis_Cohort_Est_Current_Num,
            ReadingScaledScore_Dis_Cohort_Est_Previous_Num = ReadingScaledScore_Dis_Cohort_Est_Previous_Num,
            ReadingScaledScore_Dis_Cohort_Est_Previous2_Num = ReadingScaledScore_Dis_Cohort_Est_Previous2_Num,
            ReadingScaledScore_NDi_Cohort_Est_Current_Num = ReadingScaledScore_NDi_Cohort_Est_Current_Num,
            ReadingScaledScore_NDi_Cohort_Est_Previous_Num = ReadingScaledScore_NDi_Cohort_Est_Previous_Num,
            ReadingScaledScore_NDi_Cohort_Est_Previous2_Num = ReadingScaledScore_NDi_Cohort_Est_Previous2_Num,
            ReadingScaledScore_EAL_Cohort_Est_Current_Num = ReadingScaledScore_EAL_Cohort_Est_Current_Num,
            ReadingScaledScore_EAL_Cohort_Est_Previous_Num = ReadingScaledScore_EAL_Cohort_Est_Previous_Num,
            ReadingScaledScore_EAL_Cohort_Est_Previous2_Num = ReadingScaledScore_EAL_Cohort_Est_Previous2_Num,
            ReadingScaledScore_NMo_Cohort_Est_Current_Num = ReadingScaledScore_NMo_Cohort_Est_Current_Num,
            ReadingScaledScore_NMo_Cohort_Est_Previous_Num = ReadingScaledScore_NMo_Cohort_Est_Previous_Num,
            ReadingScaledScore_NMo_Cohort_Est_Previous2_Num = ReadingScaledScore_NMo_Cohort_Est_Previous2_Num,
            MathsScaledScore_Boy_Cohort_Est_Current_Num = MathsScaledScore_Boy_Cohort_Est_Current_Num,
            MathsScaledScore_Boy_Cohort_Est_Previous_Num = MathsScaledScore_Boy_Cohort_Est_Previous_Num,
            MathsScaledScore_Boy_Cohort_Est_Previous2_Num = MathsScaledScore_Boy_Cohort_Est_Previous2_Num,
            MathsScaledScore_Grl_Cohort_Est_Current_Num = MathsScaledScore_Grl_Cohort_Est_Current_Num,
            MathsScaledScore_Grl_Cohort_Est_Previous_Num = MathsScaledScore_Grl_Cohort_Est_Previous_Num,
            MathsScaledScore_Grl_Cohort_Est_Previous2_Num = MathsScaledScore_Grl_Cohort_Est_Previous2_Num,
            MathsScaledScore_Dis_Cohort_Est_Current_Num = MathsScaledScore_Dis_Cohort_Est_Current_Num,
            MathsScaledScore_Dis_Cohort_Est_Previous_Num = MathsScaledScore_Dis_Cohort_Est_Previous_Num,
            MathsScaledScore_Dis_Cohort_Est_Previous2_Num = MathsScaledScore_Dis_Cohort_Est_Previous2_Num,
            MathsScaledScore_NDi_Cohort_Est_Current_Num = MathsScaledScore_NDi_Cohort_Est_Current_Num,
            MathsScaledScore_NDi_Cohort_Est_Previous_Num = MathsScaledScore_NDi_Cohort_Est_Previous_Num,
            MathsScaledScore_NDi_Cohort_Est_Previous2_Num = MathsScaledScore_NDi_Cohort_Est_Previous2_Num,
            MathsScaledScore_EAL_Cohort_Est_Current_Num = MathsScaledScore_EAL_Cohort_Est_Current_Num,
            MathsScaledScore_EAL_Cohort_Est_Previous_Num = MathsScaledScore_EAL_Cohort_Est_Previous_Num,
            MathsScaledScore_EAL_Cohort_Est_Previous2_Num = MathsScaledScore_EAL_Cohort_Est_Previous2_Num,
            MathsScaledScore_NMo_Cohort_Est_Current_Num = MathsScaledScore_NMo_Cohort_Est_Current_Num,
            MathsScaledScore_NMo_Cohort_Est_Previous_Num = MathsScaledScore_NMo_Cohort_Est_Previous_Num,
            MathsScaledScore_NMo_Cohort_Est_Previous2_Num = MathsScaledScore_NMo_Cohort_Est_Previous2_Num,
        };
}
