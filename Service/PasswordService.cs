using System;
using System.Collections.Generic;
using System.Text;
using Zxcvbn;

namespace Service
{
    public class PasswordService:IPasswordService
    {
        public int Post(string pass)
        {
            return (Zxcvbn.Core.EvaluatePassword(pass)).Score;
        }
    }
}
