using Core;
using Core.DTO;
using Mapster;
using RestauranteWeb.Models;

namespace RestauranteWeb.Mappers
{
    public static class FuncionarioMapper
    {
        public static FuncionarioViewModel ToViewModel(Funcionario funcionario)
        {
            return funcionario.Adapt<FuncionarioViewModel>();
        }

        public static Funcionario ToEntity(FuncionarioViewModel funcionarioViewModel)
        {
            var funcionario = funcionarioViewModel.Adapt<Funcionario>();

            // Remove formatação do CPF (remove pontos e hífens)
            if (!string.IsNullOrEmpty(funcionario.Cpf))
            {
                funcionario.Cpf = funcionario.Cpf.Replace(".", "").Replace("-", "").Trim();
                // Garante que não exceda 11 caracteres
                if (funcionario.Cpf.Length > 11)
                {
                    funcionario.Cpf = funcionario.Cpf.Substring(0, 11);
                }
            }

            // Remove formatação dos telefones (remove parênteses, hífens e espaços)
            if (!string.IsNullOrEmpty(funcionario.Telefone1))
            {
                funcionario.Telefone1 = funcionario.Telefone1.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "").Trim();
                // Garante que não exceda 11 caracteres
                if (funcionario.Telefone1.Length > 11)
                {
                    funcionario.Telefone1 = funcionario.Telefone1.Substring(0, 11);
                }
            }

            if (!string.IsNullOrEmpty(funcionario.Telefone2))
            {
                funcionario.Telefone2 = funcionario.Telefone2.Replace("(", "").Replace(")", "").Replace("-", "").Replace(" ", "").Trim();
                // Garante que não exceda 11 caracteres
                if (funcionario.Telefone2.Length > 11)
                {
                    funcionario.Telefone2 = funcionario.Telefone2.Substring(0, 11);
                }
            }

            // Remove formatação do CEP (remove hífen)
            if (!string.IsNullOrEmpty(funcionario.Cep))
            {
                funcionario.Cep = funcionario.Cep.Replace("-", "").Trim();
                // Garante que não exceda 8 caracteres
                if (funcionario.Cep.Length > 8)
                {
                    funcionario.Cep = funcionario.Cep.Substring(0, 8);
                }
            }

            // Garante limites de caracteres para outros campos
            if (!string.IsNullOrEmpty(funcionario.Rua) && funcionario.Rua.Length > 45)
            {
                funcionario.Rua = funcionario.Rua.Substring(0, 45);
            }

            if (!string.IsNullOrEmpty(funcionario.Bairro) && funcionario.Bairro.Length > 45)
            {
                funcionario.Bairro = funcionario.Bairro.Substring(0, 45);
            }

            if (!string.IsNullOrEmpty(funcionario.Nome) && funcionario.Nome.Length > 45)
            {
                funcionario.Nome = funcionario.Nome.Substring(0, 45);
            }

            if (!string.IsNullOrEmpty(funcionario.Cidade) && funcionario.Cidade.Length > 45)
            {
                funcionario.Cidade = funcionario.Cidade.Substring(0, 45);
            }

            return funcionario;
        }
        public static IEnumerable<FuncionarioViewModel> ToViewModel(IEnumerable<FuncionarioDTO>? lista)
        {
            return lista?.Adapt<IEnumerable<FuncionarioViewModel>>() ?? new List<FuncionarioViewModel>();
        }
    }
}
