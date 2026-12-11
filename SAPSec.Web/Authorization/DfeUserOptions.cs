namespace SAPSec.Web.Authorization;

/// <summary>
/// How DfE staff are recognised. Bound from the "DfeUsers" configuration section.
/// </summary>
public class DfeUserOptions
{
    public const string SectionName = "DfeUsers";

    /// <summary>
    /// The name of the organisation that identifies DfE staff (e.g. "Department for Education").
    /// </summary>
    public string OrganisationName { get; set; } = default!;
}
