using EuFuiEncontrado.Mvc.Security;
using Microsoft.AspNetCore.Identity;

var hasher = new PasswordHasher<AdminAccount>();

Console.Write("Nome do usuário administrativo: ");
var username = Console.ReadLine();

if (string.IsNullOrWhiteSpace(username))
{
    Console.WriteLine("Nome de usuário inválido.");
    return;
}

Console.Write("Digite a senha administrativa: ");

var password = new System.Text.StringBuilder();
ConsoleKeyInfo key;

do
{
    key = Console.ReadKey(intercept: true);

    if (key.Key == ConsoleKey.Backspace && password.Length > 0)
    {
        password.Length--;
    }
    else if (!char.IsControl(key.KeyChar))
    {
        password.Append(key.KeyChar);
    }
}
while (key.Key != ConsoleKey.Enter);

Console.WriteLine();

var account = new AdminAccount
{
    Username = username
};

var hash = hasher.HashPassword(account, password.ToString());

Console.WriteLine();
Console.WriteLine("Hash gerado com sucesso:");
Console.WriteLine(hash);