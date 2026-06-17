namespace NyautomatorUI.Server.Automation;

public class ObsCallVendorRequest : ObsRequestReactionBase
{
    public override string Id => "OBS.CallVendorRequest";
    public override string DisplayName => "OBS: Call Vendor Request";
    public override string Description => "Calls a vendor-registered request.";
    public override string RequestName => "CallVendorRequest";

    public string VendorName { get; set; } = string.Empty;
    public string RequestType { get; set; } = string.Empty;
    public string? RequestDataJson { get; set; } = "";

    protected override object? BuildRequestData()
        => Dict(
            ("vendorName", VendorName),
            ("requestType", RequestType),
            ("requestData", ParseJson(RequestDataJson) ?? new System.Collections.Generic.Dictionary<string, object?>())
        );
}
