using TaskFlow.API.Domain.Entities;

namespace TaskFlow.API.Application.Helpers
{
    public static class WeightCalculator
    {
        public static double Calculate(double effort, string complexity, string priority, SystemSettings s)
        {
            var cm = complexity switch
            {
                "simple"  => s.ComplexitySimple,
                "complex" => s.ComplexityComplex,
                _         => s.ComplexityMedium
            };
            var pm = priority switch
            {
                "low"      => s.PriorityLow,
                "high"     => s.PriorityHigh,
                "critical" => s.PriorityCritical,
                _          => s.PriorityMedium
            };
            return Math.Round(effort * cm * pm, 2);
        }

        public static string GetStatus(double totalWeight, SystemSettings s)
        {
            if (totalWeight <= s.WorkloadAvailableUpperLimit) return "available";
            if (totalWeight <= s.WorkloadModerateUpperLimit)  return "moderate";
            return "overloaded";
        }

        public static double GetPercent(double totalWeight, SystemSettings s)
        {
            var max = s.WorkloadModerateUpperLimit * 2; // cap at 2× moderate
            return Math.Min(Math.Round(totalWeight / max * 100, 1), 100);
        }
    }
}
