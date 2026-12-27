using CurrencyConverter;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter
{
    public interface IAuthService
    {
        bool Login(string username, string password);
    }
}
public class AuthService : IAuthService
{
    private const string ValidUser = "Admin";
    private const string ValidPassword = "123";

    public bool Login(string username, string password)
    {
        return username == ValidUser && password == ValidPassword;
    }
}