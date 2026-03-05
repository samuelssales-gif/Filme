namespace FilmeTorloni.WebAPI.Utils;

public class Criptografia
{
    public static string GerarHash(string Senha)
    { 
      return BCrypt.Net.BCrypt.HashPassword(Senha);
    }

    public static bool CompararHash(string senhaForm, string senhaBanco)

    {
        return BCrypt.Net.BCrypt.Verify(senhaForm, senhaBanco);
    }
}
