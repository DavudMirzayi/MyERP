namespace MyERP.BuildingBlocks.Application.Abstractions.Normalization
{
    public interface INationalCodeNormalizer
    {
        string NormalizeNationalCode(string nationalCode);
    }
}
