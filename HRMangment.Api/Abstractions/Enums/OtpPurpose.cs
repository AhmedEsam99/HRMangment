/*
File Name: OtpPurpose.cs
Author: Abdelrahman Tarek
Date of Creation: 01-09-2025
Version Information: 1.0.0
Dependencies: None
Contributors: Abdelrahman Tarek
Last Modified Date: 
File Description: Enum representing the purpose of OTP codes, such as email confirmation and password reset.
Application Purpose: Provides strongly-typed OTP purposes for use in authentication and security workflows.
*/

namespace athr.Abstractions.Enums
{
    public enum OtpPurpose
    {
        EmailConfirmation,
        PasswordReset
    }
}
