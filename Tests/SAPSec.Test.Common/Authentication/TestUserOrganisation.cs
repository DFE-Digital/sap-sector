using SAPSec.Core.Authentication;

namespace SAPSec.Test.Common.Authentication;

/// <summary>
/// The organisation the test user is signed in as. Defaults to the DfE organisation in a
/// non-school category so existing journeys that rely on "Find a school" keep working; school-user tests switch it
/// to <see cref="OrganisationCategoryIds.Establishment"/> with <see cref="NonDfeOrganisation"/>. DfE staff are
/// recognised by the organisation name (<see cref="DfeOrganisation"/>), not by their email address.
/// </summary>
public class TestUserOrganisation
{
    public const string DefaultCategoryId = OrganisationCategoryIds.LocalAuthority;

    public const string DefaultUrn = "123456";

    public const string DefaultPhase = "Primary";

    public const string DfeOrganisation = "Department for Education";

    public const string NonDfeOrganisation = "Test Organisation";

    public const string DefaultName = DfeOrganisation;

    public string CategoryId { get; set; } = DefaultCategoryId;

    public string Urn { get; set; } = DefaultUrn;

    public string Phase { get; set; } = DefaultPhase;

    public string Name { get; set; } = DefaultName;

    public void Reset()
    {
        CategoryId = DefaultCategoryId;
        Urn = DefaultUrn;
        Phase = DefaultPhase;
        Name = DefaultName;
    }
}
