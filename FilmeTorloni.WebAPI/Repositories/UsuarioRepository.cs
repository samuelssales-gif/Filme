using FilmeTorloni.WebAPI.BdContextFilme;
using FilmeTorloni.WebAPI.BdContextFilmes;
using FilmeTorloni.WebAPI.Interfaces;
using FilmeTorloni.WebAPI.Models;
using FilmeTorloni.WebAPI.Utils;

namespace FilmeTorloni.WebAPI.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly FilmesContext _context;

    public UsuarioRepository(FilmesContext context)
    {
        _context = context;
    }

    public Usuario BuscarPorEmailESenha(string email, string senha)
    {
        Usuario usuarioBuscado = _context.Usuarios.FirstOrDefault(u => u.Email == email)!;
        if (usuarioBuscado != null)
        {
            bool confere = Criptografia.CompararHash(senha, usuarioBuscado.Senha!);
            if (confere)
            {
                return usuarioBuscado;
            }
        }

        return null!;
    }


    public Usuario BuscarPorId(Guid id)
    {
        try
        {
            Usuario usuarioBuscado = _context.Usuarios.Find(id.ToString())!;
            if (usuarioBuscado != null)
            {
                return usuarioBuscado;
            }

            return null!;
        }
        catch (Exception)
        {

            throw;
        }
    }

    public void Cadastrar(Usuario novoUsuario)
    {
        try
        {
            novoUsuario.IdUsuario = Guid.NewGuid().ToString();
            novoUsuario.Senha = Criptografia.GerarHash(novoUsuario.Senha!);
            _context.Usuarios.Add(novoUsuario);
            _context.SaveChanges();
        }
        catch (Exception)
        {

            throw;
        }
    }
}
