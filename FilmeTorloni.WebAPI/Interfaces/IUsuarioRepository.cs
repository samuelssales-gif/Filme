using FilmeTorloni.WebAPI.Models;

namespace FilmeTorloni.WebAPI.Interfaces;

public interface IUsuarioRepository
{
    void Cadastrar(Usuario novoUsuario);

    Usuario BuscarPorId(Guid id);

    Usuario BuscarPorEmailESenha(string email, string semha);
}
