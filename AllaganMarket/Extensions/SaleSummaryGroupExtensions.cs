using AllaganMarket.Models;

namespace AllaganMarket.Extensions;

public static class SaleSummaryGroupExtensions
{
    public static string FormattedName(this SaleSummaryGroup saleSummaryGroup)
    {
        return saleSummaryGroup switch
        {
            SaleSummaryGroup.None => Loc.T("None"),
            SaleSummaryGroup.Item => Loc.T("Item"),
            SaleSummaryGroup.World => Loc.T("World"),
            SaleSummaryGroup.IsHq => Loc.T("Is HQ"),
            SaleSummaryGroup.Owner => Loc.T("Owner"),
            SaleSummaryGroup.Retainer => Loc.T("Retainer"),
            _ => saleSummaryGroup.ToString(),
        };
    }
}
