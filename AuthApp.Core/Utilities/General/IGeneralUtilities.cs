using AuthApp.Core.Consts;
using AuthApp.Core.Models.General;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;

namespace AuthApp.Core.Utilities.General
{
    public interface IGeneralUtilities
    {
        string GetOrdinalNumber(int num);
        int GetRolePriority(RoleTypes? role);
        byte[] CreateCSV<T>(IEnumerable<T> list);
        string NumberToWords(double doubleNumber);
        JwtSecurityToken DecodeJWT(string tokenString);
        DateTime UnixTimeStampToDateTime(double unixTimeStamp);
        string GenerateRandomString(int length);
    }
}
