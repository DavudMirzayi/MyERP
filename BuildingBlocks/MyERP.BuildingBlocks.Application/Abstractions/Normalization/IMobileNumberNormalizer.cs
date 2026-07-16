using System;
using System.Collections.Generic;
using System.Text;

namespace MyERP.BuildingBlocks.Application.Abstractions.Normalization
{
    public interface IMobileNumberNormalizer
    {
        string NormalizeMobileNumber(string phoneNumber);
    }
}
